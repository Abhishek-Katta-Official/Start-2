namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record SafetyReportResponse(Guid Id, Guid ReportedUserId, string ReportType, string Source, string Status, DateTimeOffset SubmittedOn, DateTimeOffset? ResolvedOn);
