namespace Matrimony.Integrations.Abstractions.Notifications;

public static class NotificationTemplateCodes
{
    public const string SignInOtp = "identity.otp";

    public const string ContactVerification = "identity.contact_verification";

    public const string PasswordReset = "identity.password_reset";

    public const string PasswordChanged = "identity.password_changed";

    public const string ProfilePublished = "profile.published";

    public const string ProfileRejected = "profile.rejected";

    public const string InterestReceived = "interest.received";

    public const string InterestAccepted = "interest.accepted";

    public const string InterestDeclined = "interest.declined";
}
