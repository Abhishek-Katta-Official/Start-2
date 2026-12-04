namespace Matrimony.Interest.DTOs.Requests;

public sealed record InterestPolicyValues(
    bool AllowSendInterest,
    bool AllowIntroductoryMessage,
    bool IntroductoryMessageRequired,
    int MaximumMessageLength,
    int MaximumPendingOutgoing,
    int MaximumPendingIncoming,
    int FreeDailyRequests,
    int PaidDailyRequests,
    int ExpirationDays,
    int ReminderDaysBeforeExpiry,
    bool AllowReminders,
    int MaximumRemindersPerRequest,
    bool AllowInformationRequest,
    int MaximumInformationRequests,
    bool AllowReinterestAfterWithdrawal,
    bool AllowReinterestAfterExpiry,
    int ReinterestCooldownDays,
    bool AllowReinterestAfterDecline,
    bool RequireSubscription,
    bool RequireMatchmakerApproval,
    bool AllowBulkInterest);
