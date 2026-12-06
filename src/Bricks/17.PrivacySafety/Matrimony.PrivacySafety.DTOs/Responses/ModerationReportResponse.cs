namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record ModerationReportResponse(Guid Id, Guid ReporterUserId, string ReportType, string Source, Guid? RelatedResourceId, string? Description, IReadOnlyList<string> EvidenceReferences, DateTimeOffset SubmittedOn);
