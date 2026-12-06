using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.PrivacySafety.Tests.PrivacySafetyTestData;

namespace Matrimony.PrivacySafety.Tests;

public sealed class ModerationTests
{
    [Theory]
    [InlineData(SafetyReportType.UnderageUser, SafetySeverity.Critical)]
    [InlineData(SafetyReportType.Scam, SafetySeverity.High)]
    [InlineData(SafetyReportType.FakeProfile, SafetySeverity.Medium)]
    [InlineData(SafetyReportType.Other, SafetySeverity.Low)]
    public void Reports_are_triaged_by_type(SafetyReportType type, SafetySeverity severity)
    {
        Assert.Equal(severity, SafetyTriageRules.Triage(type));
    }

    [Fact]
    public void A_report_cannot_target_the_reporter_and_evidence_is_capped()
    {
        Assert.Throws<BusinessRuleException>(() => SafetyReportRules.EnsureCanReport(Alice, Alice, null, []));
        Assert.Throws<BusinessRuleException>(() => SafetyReportRules.EnsureCanReport(Alice, Bob, null, Enumerable.Repeat("file", SafetyReportRules.MaximumEvidenceReferences + 1).ToList()));
    }

    [Fact]
    public void A_case_must_be_assigned_before_an_action_is_recorded()
    {
        var moderationCase = ModerationCase.Open(Report(), Now);

        Assert.Throws<BusinessRuleException>(() => moderationCase.RecordAction(ModerationActionType.Warning, "warned", Now));
        moderationCase.Assign(Moderator);
        moderationCase.RecordAction(ModerationActionType.Warning, "warned", Now);
        Assert.Equal(ModerationCaseStatus.Actioned, moderationCase.Status);
    }

    [Fact]
    public void Further_reports_raise_the_case_severity_and_count()
    {
        var moderationCase = ModerationCase.Open(Report(SafetyReportType.Other), Now);

        moderationCase.AddReport(Report(SafetyReportType.Scam));
        Assert.Equal((2, SafetySeverity.High), (moderationCase.ReportCount, moderationCase.Severity));
    }

    [Fact]
    public void A_permanent_restriction_needs_a_high_severity_case()
    {
        var error = Assert.Throws<BusinessRuleException>(() => ModerationActionRules.EnsureCanTake(ModerationActionType.PermanentRestriction, SafetySeverity.Medium, null, "fake"));

        Assert.Equal("privacy_safety.insufficient_evidence", error.Code);
    }

    [Fact]
    public void Reports_follow_their_case_through_appeal()
    {
        var report = Report();

        report.Follow(ModerationCaseStatus.Actioned, Now);
        Assert.Equal((SafetyReportStatus.Actioned, (DateTimeOffset?)Now), (report.Status, report.ResolvedOn));
        report.Follow(ModerationCaseStatus.UnderAppeal, Now);
        Assert.Equal(SafetyReportStatus.Appealed, report.Status);
    }

    [Fact]
    public void Restricted_notes_keep_only_the_most_recent_text()
    {
        var moderationCase = InvestigatedCase();

        moderationCase.AddNote(new string('n', ModerationCase.MaximumNotesLength), Moderator, Now);
        moderationCase.AddNote("latest", Moderator, Now);
        Assert.Equal(ModerationCase.MaximumNotesLength, moderationCase.RestrictedNotes!.Length);
        Assert.EndsWith("latest", moderationCase.RestrictedNotes);
    }
}
