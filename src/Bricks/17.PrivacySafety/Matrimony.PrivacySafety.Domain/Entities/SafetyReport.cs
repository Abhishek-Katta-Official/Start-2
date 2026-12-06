using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class SafetyReport : AuditableEntity
{
    private SafetyReport()
    {
    }

    public Guid ReporterUserId { get; private set; }

    public Guid ReportedUserId { get; private set; }

    public SafetyReportType ReportType { get; private set; }

    public SafetyReportSource Source { get; private set; }

    public Guid? RelatedResourceId { get; private set; }

    public string? Description { get; private set; }

    public string? EvidenceReferences { get; private set; }

    public SafetyReportStatus Status { get; private set; }

    public SafetySeverity Severity { get; private set; }

    public Guid? ModerationCaseId { get; private set; }

    public Guid? SubjectTenantId { get; private set; }

    public Guid? SubjectBranchId { get; private set; }

    public DateTimeOffset SubmittedOn { get; private set; }

    public DateTimeOffset? ResolvedOn { get; private set; }

    public static SafetyReport Submit(SafetyReportSubmission submission, DateTimeOffset now) =>
        new()
        {
            ReporterUserId = submission.ReporterUserId,
            ReportedUserId = submission.ReportedUserId,
            ReportType = submission.ReportType,
            Source = submission.Source,
            RelatedResourceId = submission.RelatedResourceId,
            Description = submission.Description,
            EvidenceReferences = submission.EvidenceReferences.Count == 0 ? null : string.Join('\n', submission.EvidenceReferences),
            Status = SafetyReportStatus.Submitted,
            Severity = SafetyTriageRules.Triage(submission.ReportType),
            SubjectTenantId = submission.Placement.TenantId,
            SubjectBranchId = submission.Placement.BranchId,
            SubmittedOn = now,
        };

    public IReadOnlyList<string> ListEvidenceReferences() => EvidenceReferences?.Split('\n', StringSplitOptions.RemoveEmptyEntries) ?? [];

    public void AttachTo(Guid moderationCaseId) => (ModerationCaseId, Status) = (moderationCaseId, SafetyReportStatus.Triaged);

    public void Follow(ModerationCaseStatus caseStatus, DateTimeOffset now)
    {
        Status = SafetyTriageRules.ReportStatusFor(caseStatus, Status);
        ResolvedOn = Status is SafetyReportStatus.Actioned or SafetyReportStatus.Dismissed ? now : ResolvedOn;
    }
}
