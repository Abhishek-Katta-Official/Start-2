using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Domain.Rules;

namespace Matrimony.Subscription.BusinessLogicServices.Helpers;

public static class SubscriptionPlanRepositoryExtensions
{
    public static async Task<SubscriptionPlan> RequirePublishedAsync(this ISubscriptionPlanRepository repository, string? code, CancellationToken cancellationToken) =>
        await repository.FindPublishedByCodeAsync(code?.Trim().ToUpperInvariant() ?? string.Empty, cancellationToken) ?? throw SubscriptionErrors.UnknownPlan();

    public static async Task<SubscriptionPlan> RequireAsync(this ISubscriptionPlanRepository repository, Guid planVersionId, CancellationToken cancellationToken) =>
        await repository.FindAsync(planVersionId, cancellationToken) ?? throw SubscriptionErrors.UnknownPlan();

    public static async Task<PlanSubscription> RequireOwnAsync(this IPlanSubscriptionRepository repository, Guid ownerUserId, Guid subscriptionId, CancellationToken cancellationToken)
    {
        var subscription = await repository.FindAsync(subscriptionId, cancellationToken);
        return subscription is not null && subscription.OwnerUserId == ownerUserId ? subscription : throw SubscriptionErrors.NotFound();
    }
}
