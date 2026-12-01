using Matrimony.Subscription.BusinessLogicServices.Helpers;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class SubscriptionMembershipTierReader(IPlanSubscriptionRepository subscriptions, TimeProvider timeProvider) : IMembershipTierReader
{
    public const string FreePlanCode = "FREE";

    public async Task<bool> HasPaidPlanAsync(Guid userId, CancellationToken cancellationToken) =>
        (await subscriptions.ListActiveForOwnerAsync(userId, timeProvider.GetUtcNow(), cancellationToken))
            .Any(subscription => !string.Equals(subscription.PlanCode, FreePlanCode, StringComparison.OrdinalIgnoreCase));
}
