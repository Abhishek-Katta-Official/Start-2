using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.PrivacySafety.Tests;

public static class PrivacySafetyTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    public static readonly Guid Alice = Guid.Parse("019b0000-0000-7000-8000-00000000a11c");

    public static readonly Guid Bob = Guid.Parse("019b0000-0000-7000-8000-000000000b0b");

    public static readonly Guid Moderator = Guid.Parse("019b0000-0000-7000-8000-00000000d0d0");

    public static readonly Guid SecondModerator = Guid.Parse("019b0000-0000-7000-8000-00000000d0d1");

    public static ConsentPurpose Purpose(bool isRequired = false, int? validityDays = null) =>
        ConsentPurpose.Define(new ConsentPurposeDefinition("marketing_email", "Offers by email", "Offers.", ConsentCategory.Marketing, isRequired, [ConsentCaptureChannel.Web, ConsentCaptureChannel.Mobile], validityDays, 1), Now.AddDays(-1));

    public static ConsentRecord GrantedRecord(int? validityDays = null) =>
        ConsentRecord.Capture(new ConsentCapture(Alice, "MARKETING_EMAIL", true, ConsentCaptureChannel.Web, 1, Alice, null, validityDays), Now);

    public static SafetyReport Report(SafetyReportType type = SafetyReportType.Harassment) =>
        SafetyReport.Submit(new SafetyReportSubmission(Alice, Bob, type, SafetyReportSource.Message, null, "Rude messages", [], MemberPlacement.None), Now);

    public static ModerationCase InvestigatedCase(SafetyReportType type = SafetyReportType.Harassment)
    {
        var moderationCase = ModerationCase.Open(Report(type), Now);
        moderationCase.Assign(Moderator);
        return moderationCase;
    }

    public static SafetyRestriction Restriction(RestrictionType type, int? durationDays = null) =>
        SafetyRestriction.Issue(new RestrictionIssue(Bob, type, "harassment", null, Moderator, durationDays), Now);
}
