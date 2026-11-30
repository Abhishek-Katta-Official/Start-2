using System.Text;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Models.ValueObjects;
using Matrimony.SharedKernel;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class AccessTokenIssuer(IOptions<JwtOptions> options, TimeProvider timeProvider) : IAccessTokenIssuer
{
    public AccessToken Issue(UserAccount user)
    {
        var settings = options.Value;
        if (Encoding.UTF8.GetByteCount(settings.SigningKey) < 32)
        {
            throw new InvalidOperationException("Jwt:SigningKey must be configured with at least 32 bytes.");
        }

        var now = timeProvider.GetUtcNow();
        var expiresOn = now.AddMinutes(settings.LifetimeMinutes);
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresOn.UtcDateTime,
            Claims = new Dictionary<string, object>
            {
                [ClaimsPrincipalReader.UserIdClaim] = user.Id.ToString(),
                [ClaimsPrincipalReader.RoleClaim] = user.Role.ToString(),
                [ClaimsPrincipalReader.PhoneClaim] = user.PhoneNumber,
            },
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
                SecurityAlgorithms.HmacSha256),
        };

        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expiresOn);
    }
}
