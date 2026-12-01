using Matrimony.Subscription.BusinessLogicServices.Helpers;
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
        var activeCodes = (await subscriptions.ListActiveForOwnerAsync(userId, timeProvider.GetUtcNow(), cancellationToken)).Select(subscription => subscription.PlanCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return (await plans.ListAsync(cancellationToken)).Any(plan => activeCodes.Contains(plan.Code) && plan.Unlocks(featureCode));
    }
}
