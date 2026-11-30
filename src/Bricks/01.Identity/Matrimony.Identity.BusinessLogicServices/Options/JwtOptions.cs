namespace Matrimony.Identity.BusinessLogicServices.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "matrimony";

    public string Audience { get; set; } = "matrimony-portals";

    public string SigningKey { get; set; } = string.Empty;

    public int LifetimeMinutes { get; set; } = 480;
}
