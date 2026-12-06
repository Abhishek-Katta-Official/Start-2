using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.SharedKernel.Safety;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class PrivacySafetyOutboxDispatcher(IPrivacySafetyOutboxRepository outbox, IPrivacySafetyUnitOfWork unitOfWork, IEnumerable<IPrivacySafetyEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "privacy-safety.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<PrivacySafetyOutboxDispatcher>().DispatchAsync(cancellationToken);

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

    private async Task PublishAsync(PrivacySafetyOutboxMessage message, CancellationToken cancellationToken)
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

    private static PrivacySafetyEventEnvelope ToEnvelope(PrivacySafetyOutboxMessage message) =>
        new(message.Id, message.EventType, message.EventVersion, message.SubjectUserId, message.RelatedUserId, message.Code, message.OccurredOn);
}
