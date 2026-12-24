using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.SharedKernel.Outbox;
using Matrimony.SharedKernel.Profiles;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileOutboxDispatcher(IProfileOutboxRepository outbox, IProfileUnitOfWork unitOfWork, IEnumerable<IProfileEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "profile.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<ProfileOutboxDispatcher>().DispatchAsync, cancellationToken);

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

    private async Task PublishAsync(ProfileOutboxMessage message, CancellationToken cancellationToken)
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

    private static ProfileEventEnvelope ToEnvelope(ProfileOutboxMessage message) =>
        new(message.Id, message.EventType, message.ProfileId, message.OwnerUserId, message.Payload, message.OccurredOn);
}
