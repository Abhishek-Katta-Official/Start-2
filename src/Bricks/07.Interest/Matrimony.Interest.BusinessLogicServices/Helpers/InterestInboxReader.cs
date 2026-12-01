using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestInboxReader(
    IInterestRequestRepository interests,
    IEngagementSettingsRepository settings,
    IMatchProfileSource profiles,
    IMembershipTierReader tiers,
    TimeProvider timeProvider)
{
    public async Task<InterestInboxResponse> ReadAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var all = await interests.ListForMemberAsync(memberUserId, cancellationToken);
        var people = await profiles.MapPublishedByUserAsync(cancellationToken);
        var hasPaidPlan = await tiers.HasPaidPlanAsync(memberUserId, cancellationToken);
        var limit = (await settings.ReadCurrentAsync(cancellationToken)).DailyLimitFor(hasPaidPlan);
        var sentToday = await interests.CountSentSinceAsync(memberUserId, InterestSendGuard.StartOfDay(timeProvider.GetUtcNow()), cancellationToken);
        return all.MapToInbox(memberUserId, people, sentToday, limit, hasPaidPlan);
    }
}
