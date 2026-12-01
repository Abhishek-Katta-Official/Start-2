using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.Domain.Entities;
using Matrimony.SharedKernel;
using Microsoft.IdentityModel.Tokens;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class TokenDescriptorFactory
{
    public static SecurityTokenDescriptor Create(UserAccount user, JwtOptions options, DateTimeOffset now) => new()
    {
        Issuer = options.Issuer,
        Audience = options.Audience,
        IssuedAt = now.UtcDateTime,
        NotBefore = now.UtcDateTime,
        Expires = now.AddMinutes(options.LifetimeMinutes).UtcDateTime,
        Claims = CreateClaims(user),
        SigningCredentials = options.CreateSigningCredentials(),
    };

    private static Dictionary<string, object> CreateClaims(UserAccount user) => new()
    {
        [ClaimsPrincipalReader.UserIdClaim] = user.Id.ToString(),
        [ClaimsPrincipalReader.RoleClaim] = user.Role.ToString(),
        [ClaimsPrincipalReader.PhoneClaim] = user.PhoneNumber,
    };
}
