namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record MyRestrictionResponse(Guid Id, string RestrictionType, string Status, DateTimeOffset? StartsOn, DateTimeOffset? EndsOn, string AppealStatus, string? AppealDecisionReason);
