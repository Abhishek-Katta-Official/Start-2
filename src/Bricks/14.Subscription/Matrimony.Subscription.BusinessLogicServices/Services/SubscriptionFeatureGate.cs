using Matrimony.Subscription.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class SubscriptionFeatureGate(
    IPlanSubscriptionRepository subscriptions,
    ISubscriptionPlanRepository plans,
    TimeProvider timeProvider) : IFeatureGate
{
    public async Task<bool> IsEnabledAsync(Guid userId, string featureCode, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var activePlanCodes = (await subscriptions.ListForOwnerAsync(userId, cancellationToken))
            .Where(subscription => subscription.IsActiveOn(now))
            .Select(subscription => subscription.PlanCode)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var catalogue = await plans.ListAsync(cancellationToken);
        return catalogue.Any(plan => activePlanCodes.Contains(plan.Code) && plan.Unlocks(featureCode));
    }
}
