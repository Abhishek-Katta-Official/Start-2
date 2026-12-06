namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record ModerationCaseDetailResponse(ModerationCaseResponse Case, string? RestrictedNotes, IReadOnlyList<ModerationReportResponse> Reports);
