using Matrimony.SharedKernel.Subscriptions;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Domain.Rules;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class EntitlementReader(IPlanSubscriptionRepository subscriptions, ISubscriptionPlanRepository plans, TimeProvider timeProvider) : IEntitlementReader
{
    public async Task<EntitlementDecision> EvaluateAsync(Guid userId, string featureCode, CancellationToken cancellationToken) =>
        EntitlementRules.Find(await ListAsync(userId, cancellationToken), featureCode);

    public async Task<IReadOnlyList<EntitlementDecision>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        var active = (await subscriptions.ListForOwnerAsync(userId, cancellationToken)).Where(subscription => subscription.IsActiveOn(timeProvider.GetUtcNow()));
        return EntitlementRules.Combine(await plans.ListByIdsAsync(active.Select(subscription => subscription.PlanVersionId).Distinct().ToList(), cancellationToken));
    }
}
