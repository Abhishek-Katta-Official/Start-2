using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Subscriptions;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class SubscriptionFeatureGate(IEntitlementReader entitlements) : IFeatureGate
{
    public async Task<bool> IsEnabledAsync(Guid userId, string featureCode, CancellationToken cancellationToken) =>
        (await entitlements.EvaluateAsync(userId, featureCode, cancellationToken)).IsAllowed;
}
