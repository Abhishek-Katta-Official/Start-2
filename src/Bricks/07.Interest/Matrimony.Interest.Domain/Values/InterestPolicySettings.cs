namespace Matrimony.Interest.Domain.Values;

public sealed record InterestPolicySettings(
    bool AllowSendInterest = true,
    bool AllowIntroductoryMessage = true,
    bool IntroductoryMessageRequired = false,
    int MaximumMessageLength = 500,
    int MaximumPendingOutgoing = 20,
    int MaximumPendingIncoming = 200,
    int FreeDailyRequests = 5,
    int PaidDailyRequests = 10,
    int ExpirationDays = 14,
    int ReminderDaysBeforeExpiry = 3,
    bool AllowReminders = true,
    int MaximumRemindersPerRequest = 1,
    bool AllowInformationRequest = true,
    int MaximumInformationRequests = 2,
    bool AllowReinterestAfterWithdrawal = true,
    bool AllowReinterestAfterExpiry = true,
    int ReinterestCooldownDays = 7,
    bool AllowReinterestAfterDecline = false,
    bool RequireSubscription = false,
    bool RequireMatchmakerApproval = false,
    bool AllowBulkInterest = false,
    int ReplyNudgeThreshold = Rules.InterestReplyNudgeRules.DefaultThreshold,
    int ReplyNudgeAfterDays = Rules.InterestReplyNudgeRules.DefaultAfterDays)
{
    public static InterestPolicySettings Default => new();

    public int DailyLimitFor(bool hasPaidPlan) => hasPaidPlan ? PaidDailyRequests : FreeDailyRequests;
}
