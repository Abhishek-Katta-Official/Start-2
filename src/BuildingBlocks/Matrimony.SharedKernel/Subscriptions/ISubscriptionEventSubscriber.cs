namespace Matrimony.SharedKernel.Subscriptions;

public interface ISubscriptionEventSubscriber
{
    Task HandleAsync(SubscriptionEventEnvelope subscriptionEvent, CancellationToken cancellationToken);
}
