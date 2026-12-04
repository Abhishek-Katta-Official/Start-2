using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestSummaryReader(IInterestRequestRepository interests, IMembershipTierReader tiers, InterestClock clock)
{
    public async Task<InterestSummaryResponse> ReadAsync(Guid memberUserId, InterestPolicySettings settings, CancellationToken cancellationToken)
    {
        var hasPaidPlan = await tiers.HasPaidPlanAsync(memberUserId, cancellationToken);
        var sentToday = await interests.CountSentSinceAsync(memberUserId, InterestClock.StartOfDay(clock.Now), cancellationToken);
        return (await interests.CountForMemberAsync(memberUserId, cancellationToken)).MapToSummary(sentToday, settings.DailyLimitFor(hasPaidPlan), hasPaidPlan);
    }
}
