using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Domain.Rules;

namespace Matrimony.Subscription.BusinessLogicServices.Helpers;

public sealed class SubscriptionActivator(IPlanSubscriptionRepository subscriptions, SubscriptionRecorder recorder, TimeProvider timeProvider)
{
    public async Task ActivateAsync(PlanSubscription subscription, string reason, Guid? actorUserId, CancellationToken cancellationToken)
    {
        var replaced = await ListReplacedAsync(subscription, cancellationToken);
        recorder.Record(subscription, subscription.Activate(reason, timeProvider.GetUtcNow()), actorUserId);
        foreach (var previous in replaced) recorder.Record(previous, previous.Cancel(SubscriptionReasons.Replaced, timeProvider.GetUtcNow()), actorUserId);
    }

    private async Task<IReadOnlyList<PlanSubscription>> ListReplacedAsync(PlanSubscription subscription, CancellationToken cancellationToken) =>
        (await subscriptions.ListForOwnerAsync(subscription.OwnerUserId, cancellationToken))
            .Where(other => other.Id != subscription.Id && other.Kind == subscription.Kind && other.Status == Domain.Enums.PlanSubscriptionStatus.Active)
            .ToList();
}
