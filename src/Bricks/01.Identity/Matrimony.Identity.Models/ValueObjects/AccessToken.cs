namespace Matrimony.Identity.Models.ValueObjects;

public sealed record AccessToken(string Token, DateTimeOffset ExpiresOn);
