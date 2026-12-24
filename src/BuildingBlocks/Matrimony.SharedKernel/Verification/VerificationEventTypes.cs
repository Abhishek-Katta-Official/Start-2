namespace Matrimony.SharedKernel.Verification;

public static class VerificationEventTypes
{
    public const string Submitted = "VerificationSubmitted";

    public const string MoreInformationRequested = "VerificationMoreInformationRequested";

    public const string Approved = "VerificationApproved";

    public const string NotApproved = "VerificationNotApproved";

    public const string AppealUpheld = "VerificationAppealUpheld";

    public const string ExpiringSoon = "VerificationExpiringSoon";

    public const string Expired = "VerificationExpired";

    public const string ClaimChanged = "VerificationClaimChanged";

    public const string Withdrawn = "VerificationWithdrawn";
}
