using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class EngagementSettingsMapper
{
    public static EngagementSettingsResponse MapToEngagementSettings(this InterestPolicySettings settings, DateTimeOffset? updatedOn) =>
        new(settings.ExpirationDays, settings.ReinterestCooldownDays, settings.FreeDailyRequests, settings.PaidDailyRequests, settings.ReplyNudgeThreshold, settings.ReplyNudgeAfterDays, updatedOn);

    public static InterestPolicySettings MapToSettings(this EngagementSettingsRequest request, InterestPolicySettings current) =>
        current with
        {
            ExpirationDays = request.InterestExpiryDays,
            ReinterestCooldownDays = request.CoolingOffDays,
            FreeDailyRequests = request.FreeDailyInterestLimit,
            PaidDailyRequests = request.PaidDailyInterestLimit,
            ReplyNudgeThreshold = request.ReplyNudgeThreshold ?? current.ReplyNudgeThreshold,
            ReplyNudgeAfterDays = request.ReplyNudgeAfterDays ?? current.ReplyNudgeAfterDays,
            ReminderDaysBeforeExpiry = Math.Min(current.ReminderDaysBeforeExpiry, Math.Max(request.InterestExpiryDays - 1, 0)),
        };
}
