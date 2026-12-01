namespace Matrimony.Interest.DTOs.Responses;

public sealed record EngagementSettingsResponse(int InterestExpiryDays, int CoolingOffDays, int FreeDailyInterestLimit, int PaidDailyInterestLimit, DateTimeOffset? UpdatedOn);
