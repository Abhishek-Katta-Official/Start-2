using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Rules;

public static class IdentityErrors
{
    public static BusinessRuleException InvalidCredentials() =>
        new("identity.invalid_credentials", "The sign-in details are incorrect or the account can't sign in right now.");

    public static BusinessRuleException Locked(DateTimeOffset until) =>
        new("identity.locked", $"Too many failed attempts. Try again after {until:HH:mm} UTC or contact support.");

    public static BusinessRuleException SessionExpired() =>
        new("identity.session_expired", "Your session has ended. Sign in again.");

    public static BusinessRuleException ChallengeInvalid() =>
        new("identity.challenge_invalid", "This code has expired, was already used or is incorrect. Request a new code.");

    public static BusinessRuleException TenantSuspended() =>
        new("identity.tenant_suspended", "Your bureau is suspended or closed, so staff can't sign in. Contact the platform team.");

    public static BusinessRuleException NotFound(string what) =>
        new("identity.not_found", $"That {what} was not found.");

    public static BusinessRuleException OtpExpired() => new("identity.otp_expired", "This code has expired or was already used. Request a new code.");
}
