namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record SafetyRestrictionResponse(Guid Id, Guid SubjectUserId, string RestrictionType, string ReasonCode, string Status, DateTimeOffset? StartsOn, DateTimeOffset? EndsOn, Guid IssuedByUserId, Guid? ApprovedByUserId, Guid? ModerationCaseId, string AppealStatus, string? AppealStatement, string? AppealDecisionReason);
