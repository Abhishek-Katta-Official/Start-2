namespace Matrimony.PrivacySafety.Domain.Rules;

public static class SafetyReportRules
{
    public const int MaximumDescriptionLength = 2000;

    public const int MaximumEvidenceReferences = 5;

    public const int MaximumEvidenceReferenceLength = 300;

    public static void EnsureCanReport(Guid reporterUserId, Guid reportedUserId, string? description, IReadOnlyList<string> evidenceReferences)
    {
        if (reporterUserId == reportedUserId || reportedUserId == Guid.Empty) throw PrivacySafetyErrors.Invalid("invalid_report", "Choose another member to report.");
        if (description?.Length > MaximumDescriptionLength) throw PrivacySafetyErrors.Invalid("invalid_report", $"The description can be at most {MaximumDescriptionLength} characters.");
        if (evidenceReferences.Count > MaximumEvidenceReferences || evidenceReferences.Any(reference => reference.Length > MaximumEvidenceReferenceLength)) throw PrivacySafetyErrors.Invalid("invalid_report", $"Attach at most {MaximumEvidenceReferences} pieces of evidence.");
    }
}
