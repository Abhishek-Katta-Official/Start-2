using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class SafetyTriageRules
{
    public static SafetySeverity Triage(SafetyReportType reportType) =>
        reportType switch
        {
            SafetyReportType.UnderageUser => SafetySeverity.Critical,
            SafetyReportType.Scam or SafetyReportType.Harassment or SafetyReportType.Impersonation or SafetyReportType.HateSpeech => SafetySeverity.High,
            SafetyReportType.FakeProfile or SafetyReportType.InappropriateContent => SafetySeverity.Medium,
            _ => SafetySeverity.Low,
        };

    public static SafetyReportStatus ReportStatusFor(ModerationCaseStatus caseStatus, SafetyReportStatus current) =>
        caseStatus switch
        {
            ModerationCaseStatus.Investigating => SafetyReportStatus.Investigating,
            ModerationCaseStatus.Actioned => SafetyReportStatus.Actioned,
            ModerationCaseStatus.Dismissed => SafetyReportStatus.Dismissed,
            ModerationCaseStatus.UnderAppeal => SafetyReportStatus.Appealed,
            _ => current,
        };
}
