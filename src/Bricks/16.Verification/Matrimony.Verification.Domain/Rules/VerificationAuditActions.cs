namespace Matrimony.Verification.Domain.Rules;

public static class VerificationAuditActions
{
    public const string Requested = "case.requested";

    public const string EvidenceAdded = "evidence.added";

    public const string EvidenceRemoved = "evidence.removed";

    public const string EvidenceOpened = "evidence.opened";

    public const string EvidencePurged = "evidence.purged";

    public const string Submitted = "case.submitted";

    public const string Claimed = "case.claimed";

    public const string Decided = "case.decided";

    public const string Appealed = "case.appealed";

    public const string Withdrawn = "case.withdrawn";

    public const string Expired = "case.expired";
}
