using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestSendGuard(IInterestRequestRepository interests, IMatchProfileSource profiles, IMembershipTierReader tiers)
{
    public async Task EnsureCanSendAsync(Guid senderUserId, Guid receiverUserId, EngagementSettings settings, DateTimeOffset now, CancellationToken cancellationToken)
    {
        await profiles.RequirePublishedAsync(senderUserId, "interest.sender_not_published", "Your profile must be verified and published before you send interests.", cancellationToken);
        await profiles.RequirePublishedAsync(receiverUserId, "interest.receiver_not_available", "This profile is not available.", cancellationToken);
        InterestSendingRules.EnsureNoOpenInterest(await interests.FindOpenBetweenAsync(senderUserId, receiverUserId, cancellationToken), senderUserId);
        InterestSendingRules.EnsureCoolingOffPassed(await interests.FindLastDeclinedOnAsync(senderUserId, receiverUserId, cancellationToken), settings.CoolingOffDays, now);
        await EnsureWithinDailyLimitAsync(senderUserId, settings, now, cancellationToken);
    }

    private async Task EnsureWithinDailyLimitAsync(Guid senderUserId, EngagementSettings settings, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var hasPaidPlan = await tiers.HasPaidPlanAsync(senderUserId, cancellationToken);
        var sentToday = await interests.CountSentSinceAsync(senderUserId, StartOfDay(now), cancellationToken);
        InterestSendingRules.EnsureWithinDailyLimit(sentToday, settings.DailyLimitFor(hasPaidPlan), hasPaidPlan);
    }

    public static DateTimeOffset StartOfDay(DateTimeOffset now) => new(now.UtcDateTime.Date, TimeSpan.Zero);
}
