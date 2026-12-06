namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record ModerationCaseResponse(Guid Id, Guid SubjectUserId, string CaseType, string Severity, string Status, int ReportCount, Guid? AssignedToUserId, string? ActionTaken, string? ResolutionCode, DateTimeOffset OpenedOn, DateTimeOffset? ResolvedOn);
