using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestPolicyMapper
{
    public static InterestPolicyValues MapToValues(this InterestPolicySettings settings) =>
        new(
            settings.AllowSendInterest, settings.AllowIntroductoryMessage, settings.IntroductoryMessageRequired, settings.MaximumMessageLength,
            settings.MaximumPendingOutgoing, settings.MaximumPendingIncoming, settings.FreeDailyRequests, settings.PaidDailyRequests,
            settings.ExpirationDays, settings.ReminderDaysBeforeExpiry, settings.AllowReminders, settings.MaximumRemindersPerRequest,
            settings.AllowInformationRequest, settings.MaximumInformationRequests, settings.AllowReinterestAfterWithdrawal, settings.AllowReinterestAfterExpiry,
            settings.ReinterestCooldownDays, settings.AllowReinterestAfterDecline, settings.RequireSubscription, settings.RequireMatchmakerApproval, settings.AllowBulkInterest,
            settings.ReplyNudgeThreshold, settings.ReplyNudgeAfterDays);

    public static InterestPolicySettings MapToSettings(this InterestPolicyValues values) =>
        new(
            values.AllowSendInterest, values.AllowIntroductoryMessage, values.IntroductoryMessageRequired, values.MaximumMessageLength,
            values.MaximumPendingOutgoing, values.MaximumPendingIncoming, values.FreeDailyRequests, values.PaidDailyRequests,
            values.ExpirationDays, values.ReminderDaysBeforeExpiry, values.AllowReminders, values.MaximumRemindersPerRequest,
            values.AllowInformationRequest, values.MaximumInformationRequests, values.AllowReinterestAfterWithdrawal, values.AllowReinterestAfterExpiry,
            values.ReinterestCooldownDays, values.AllowReinterestAfterDecline, values.RequireSubscription, values.RequireMatchmakerApproval, values.AllowBulkInterest,
            values.ReplyNudgeThreshold, values.ReplyNudgeAfterDays);

    public static InterestPolicyResponse MapToResponse(this InterestPolicy policy) =>
        new(policy.Id, policy.Scope.ToString(), policy.ScopeId, policy.Status.ToString(), policy.Version, policy.Settings.MapToValues(), policy.Notes, policy.EffectiveFrom, policy.EffectiveTo);

    public static EffectiveInterestPolicyResponse MapToResponse(this EffectiveInterestPolicy policy) => new(policy.Version, policy.Settings.MapToValues());
}
