using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.SharedKernel.Members;

namespace Matrimony.PrivacySafety.Domain.Values;

public sealed record SafetyReportSubmission(
    Guid ReporterUserId,
    Guid ReportedUserId,
    SafetyReportType ReportType,
    SafetyReportSource Source,
    Guid? RelatedResourceId,
    string? Description,
    IReadOnlyList<string> EvidenceReferences,
    MemberPlacement Placement);
