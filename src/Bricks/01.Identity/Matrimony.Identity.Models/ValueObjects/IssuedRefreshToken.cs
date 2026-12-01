namespace Matrimony.Identity.Models.ValueObjects;

public sealed record IssuedRefreshToken(string Token, DateTimeOffset ExpiresOn);
