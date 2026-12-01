namespace Matrimony.Identity.BusinessLogicServices.Options;

public sealed class OtpOptions
{
    public const string SectionName = "Identity:Otp";

    public int LifetimeMinutes { get; set; } = 5;

    public bool ExposeCodeInResponse { get; set; }

    public TimeSpan Lifetime => TimeSpan.FromMinutes(LifetimeMinutes);
}
