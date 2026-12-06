using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Repositories;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class SubscriptionMembershipTierReader(IPlanSubscriptionRepository subscriptions, TimeProvider timeProvider) : IMembershipTierReader
{
    public async Task<bool> HasPaidPlanAsync(Guid userId, CancellationToken cancellationToken) =>
        (await subscriptions.ListForOwnerAsync(userId, cancellationToken)).Any(subscription => subscription.IsActiveOn(timeProvider.GetUtcNow()) && subscription.PriceMinorUnits > 0);
}
