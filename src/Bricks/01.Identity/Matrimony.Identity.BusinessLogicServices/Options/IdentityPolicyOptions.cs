namespace Matrimony.Identity.BusinessLogicServices.Options;

public sealed class IdentityPolicyOptions
{
    public const string SectionName = "Identity:Policy";

    public int PasswordMinimumLength { get; set; } = 12;

    public int MaximumFailedAttempts { get; set; } = 5;

    public int LockoutMinutes { get; set; } = 15;

    public int AccessTokenMinutes { get; set; } = 15;

    public int RefreshTokenDays { get; set; } = 30;

    public int MaximumConcurrentSessions { get; set; } = 5;

    public int VerificationCodeMinutes { get; set; } = 5;

    public int PasswordResetMinutes { get; set; } = 15;

    public int MaximumChallengesPerHour { get; set; } = 5;

    public TimeSpan SessionLifetime => TimeSpan.FromDays(RefreshTokenDays);
}
