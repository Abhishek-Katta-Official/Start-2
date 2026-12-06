namespace Matrimony.PrivacySafety.DTOs.Requests;

public sealed record SubmitSafetyReportRequest(Guid ReportedUserId, string ReportType, string Source, Guid? RelatedResourceId, string? Description, IReadOnlyList<string>? EvidenceReferences);
