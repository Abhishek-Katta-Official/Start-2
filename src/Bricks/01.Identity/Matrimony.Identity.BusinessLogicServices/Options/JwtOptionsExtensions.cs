using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Matrimony.Identity.BusinessLogicServices.Options;

public static class JwtOptionsExtensions
{
    public static SigningCredentials CreateSigningCredentials(this JwtOptions options) =>
        Encoding.UTF8.GetByteCount(options.SigningKey) >= 32
            ? new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)), SecurityAlgorithms.HmacSha256)
            : throw new InvalidOperationException("Jwt:SigningKey must be configured with at least 32 bytes.");
}
