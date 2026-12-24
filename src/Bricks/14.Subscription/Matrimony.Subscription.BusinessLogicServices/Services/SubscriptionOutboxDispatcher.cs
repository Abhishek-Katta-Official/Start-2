using Matrimony.SharedKernel.Outbox;
using Matrimony.SharedKernel.Subscriptions;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class SubscriptionOutboxDispatcher(ISubscriptionOutboxRepository outbox, ISubscriptionUnitOfWork unitOfWork, IEnumerable<ISubscriptionEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "subscription.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<SubscriptionOutboxDispatcher>().DispatchAsync, cancellationToken);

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

    private async Task PublishAsync(SubscriptionOutboxMessage message, CancellationToken cancellationToken)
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

    private static SubscriptionEventEnvelope ToEnvelope(SubscriptionOutboxMessage message) =>
        new(message.Id, message.EventType, message.SubscriptionId, message.OwnerUserId, message.PlanCode, message.Status, message.OccurredOn);
}
