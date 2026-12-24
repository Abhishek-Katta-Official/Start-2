using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.SharedKernel.Outbox;
using Matrimony.SharedKernel.Preferences;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceOutboxDispatcher(IPreferenceOutboxRepository outbox, IPreferenceUnitOfWork unitOfWork, IEnumerable<IPreferenceEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "preferences.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<PreferenceOutboxDispatcher>().DispatchAsync, cancellationToken);

    public async Task<int> DispatchAsync(CancellationToken cancellationToken)
    {
        var pending = await outbox.ListPendingAsync(BatchSize, cancellationToken);
        foreach (var message in pending)
        {
            await PublishAsync(message, cancellationToken);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return pending.Count;
    }

    private async Task PublishAsync(PreferenceOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await Task.WhenAll(subscribers.Select(subscriber => subscriber.HandleAsync(ToEnvelope(message), cancellationToken)));
            message.MarkPublished(timeProvider.GetUtcNow());
        }
        catch (Exception exception)
        {
            message.MarkFailed(exception.Message);
        }
    }

    private static PreferenceEventEnvelope ToEnvelope(PreferenceOutboxMessage message) =>
        new(message.Id, message.EventType, message.PreferenceSetId, message.OwnerUserId, message.Payload, message.OccurredOn);
}
