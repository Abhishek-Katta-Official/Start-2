namespace Matrimony.Integrations.Abstractions.Notifications;

public static class NotificationTemplateCodes
{
    public const string SignInOtp = "identity.otp";

    public const string ContactVerification = "identity.contact_verification";

    public const string PasswordReset = "identity.password_reset";

    public const string PasswordChanged = "identity.password_changed";

    public const string ProfilePublished = "profile.published";

    public const string ProfileRejected = "profile.rejected";

    public const string ProfileStatusChanged = "profile.status_changed";

    public const string ProfileMediaReviewed = "profile.media_reviewed";

    public const string InterestReceived = "interest.received";

    public const string InterestAccepted = "interest.accepted";

    public const string InterestDeclined = "interest.declined";

    public const string InterestWithdrawn = "interest.withdrawn";

    public const string InterestInformationRequested = "interest.information_requested";

    public const string InterestInformationResponded = "interest.information_responded";

    public const string InterestReminder = "interest.reminder";

    public const string InterestExpired = "interest.expired";

    public const string InterestCancelled = "interest.cancelled";

    public const string MemberCreated = "member.created";

    public const string MemberUserLinked = "member.user_linked";

    public const string MemberUserUnlinked = "member.user_unlinked";

    public const string MemberAccessGranted = "member.access_granted";

    public const string MemberAccessRevoked = "member.access_revoked";

    public const string MemberStatusChanged = "member.status_changed";

    public const string OnboardingStatusChanged = "onboarding.status_changed";

    public const string SearchNewMatches = "search.new_matches";

    public const string ShortlistReminder = "shortlist.reminder";

    public const string TenantInvitation = "tenant.invitation";

    public const string ChatMessageReceived = "chat.message_received";

    public const string VerificationApproved = "verification.approved";

    public const string VerificationNotApproved = "verification.not_approved";

    public const string VerificationMoreInformation = "verification.more_information";

    public const string VerificationExpiring = "verification.expiring";

    public const string VerificationEnded = "verification.ended";

    public const string MatchmakerAssigned = "matchmaker.assigned";

    public const string MatchmakerEnded = "matchmaker.ended";

    public const string MatchmakerPermissionRecorded = "matchmaker.permission_recorded";

    public const string MatchmakerProposal = "matchmaker.proposal";

    public const string BranchMoveAsked = "branch.move_asked";

    public const string BranchMoved = "branch.moved";
}
