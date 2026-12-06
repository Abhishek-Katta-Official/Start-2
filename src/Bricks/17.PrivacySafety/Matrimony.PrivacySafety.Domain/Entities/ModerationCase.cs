using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class ModerationCase : AuditableEntity
{
    public const int MaximumNotesLength = 8000;

    private ModerationCase()
    {
    }

    public Guid SourceReportId { get; private set; }

    public Guid SubjectUserId { get; private set; }

    public SafetyReportType CaseType { get; private set; }

    public SafetySeverity Severity { get; private set; }

    public ModerationCaseStatus Status { get; private set; }

    public int ReportCount { get; private set; }

    public Guid? AssignedToUserId { get; private set; }

    public string? RestrictedNotes { get; private set; }

    public ModerationActionType? ActionTaken { get; private set; }

    public string? ResolutionCode { get; private set; }

    public Guid? SubjectTenantId { get; private set; }

    public Guid? SubjectBranchId { get; private set; }

    public DateTimeOffset OpenedOn { get; private set; }

    public DateTimeOffset? ResolvedOn { get; private set; }

    public bool IsOpen => Status is ModerationCaseStatus.Open or ModerationCaseStatus.Investigating or ModerationCaseStatus.UnderAppeal;

    public static ModerationCase Open(SafetyReport report, DateTimeOffset now) =>
        new()
        {
            SourceReportId = report.Id,
            SubjectUserId = report.ReportedUserId,
            CaseType = report.ReportType,
            Severity = report.Severity,
            Status = ModerationCaseStatus.Open,
            ReportCount = 1,
            SubjectTenantId = report.SubjectTenantId,
            SubjectBranchId = report.SubjectBranchId,
            OpenedOn = now,
        };

    public void AddReport(SafetyReport report) => (ReportCount, Severity) = (ReportCount + 1, report.Severity > Severity ? report.Severity : Severity);

    public void Assign(Guid moderatorUserId)
    {
        ModerationCaseLifecycle.EnsureCanAssign(Status);
        (AssignedToUserId, Status) = (moderatorUserId, Status == ModerationCaseStatus.Open ? ModerationCaseStatus.Investigating : Status);
    }

    public void AddNote(string note, Guid authorUserId, DateTimeOffset now)
    {
        var entry = $"[{now:yyyy-MM-dd HH:mm}] {authorUserId}: {note}";
        var combined = RestrictedNotes is null ? entry : $"{RestrictedNotes}\n{entry}";
        RestrictedNotes = combined.Length > MaximumNotesLength ? combined[^MaximumNotesLength..] : combined;
    }

    public void RecordAction(ModerationActionType action, string resolutionCode, DateTimeOffset now)
    {
        var next = action == ModerationActionType.Dismiss ? ModerationCaseStatus.Dismissed : ModerationCaseStatus.Actioned;
        ModerationCaseLifecycle.EnsureCanMove(Status, next);
        (Status, ActionTaken, ResolutionCode, ResolvedOn) = (next, action, resolutionCode, now);
    }

    public void OpenAppeal()
    {
        ModerationCaseLifecycle.EnsureCanMove(Status, ModerationCaseStatus.UnderAppeal);
        Status = ModerationCaseStatus.UnderAppeal;
    }

    public void CloseAppeal(string resolutionCode, DateTimeOffset now)
    {
        ModerationCaseLifecycle.EnsureCanMove(Status, ModerationCaseStatus.Closed);
        (Status, ResolutionCode, ResolvedOn) = (ModerationCaseStatus.Closed, resolutionCode, now);
    }
}
