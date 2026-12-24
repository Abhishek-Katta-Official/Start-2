namespace Matrimony.Verification.Domain.Rules;

public static class VerificationReasonCodes
{
    public const string DocumentUnreadable = "DOCUMENT_UNREADABLE";

    public const string DocumentIncomplete = "DOCUMENT_INCOMPLETE";

    public const string DocumentNotAccepted = "DOCUMENT_NOT_ACCEPTED";

    public const string DetailsDoNotMatch = "DETAILS_DO_NOT_MATCH";

    public const string CouldNotConfirm = "COULD_NOT_CONFIRM";

    public const string ValidityEnded = "VALIDITY_ENDED";

    public const string ClaimChanged = "CLAIM_CHANGED";

    public const string Renewed = "RENEWED";

    public const string WithdrawnByMember = "WITHDRAWN_BY_MEMBER";

    public const string AccountClosing = "ACCOUNT_CLOSING";

    public static readonly IReadOnlyList<string> ForReviewers = [DocumentUnreadable, DocumentIncomplete, DocumentNotAccepted, DetailsDoNotMatch, CouldNotConfirm];

    private static readonly IReadOnlyDictionary<string, string> Messages = new Dictionary<string, string>
    {
        [DocumentUnreadable] = "We could not read the document. Upload a clear photo or PDF.",
        [DocumentIncomplete] = "Part of the document is missing. Upload every page that shows the detail.",
        [DocumentNotAccepted] = "This kind of document can't be used for this check.",
        [DetailsDoNotMatch] = "The document and your profile show different details. Correct your profile or upload another document.",
        [CouldNotConfirm] = "We could not confirm this detail from the document.",
        [ValidityEnded] = "The check reached the end of its validity. You can ask for it again.",
        [ClaimChanged] = "This detail changed on the profile after the check, so the check no longer applies.",
        [Renewed] = "A newer check replaced this one.",
        [WithdrawnByMember] = "The check was withdrawn and its files were deleted.",
        [AccountClosing] = "The check ended because the membership is closing.",
    };

    public static string? Explain(string? reasonCode) => reasonCode is null ? null : Messages.GetValueOrDefault(reasonCode);

    public static string RequireForReviewers(string? reasonCode) =>
        reasonCode is not null && ForReviewers.Contains(reasonCode) ? reasonCode : throw VerificationErrors.Invalid("reason_required", "Choose one of the listed reasons.");
}
