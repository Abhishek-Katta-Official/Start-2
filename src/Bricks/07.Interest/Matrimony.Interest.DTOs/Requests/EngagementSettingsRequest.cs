namespace Matrimony.Interest.DTOs.Requests;

public sealed record EngagementSettingsRequest(int InterestExpiryDays, int CoolingOffDays, int FreeDailyInterestLimit, int PaidDailyInterestLimit, int? ReplyNudgeThreshold = null, int? ReplyNudgeAfterDays = null);
