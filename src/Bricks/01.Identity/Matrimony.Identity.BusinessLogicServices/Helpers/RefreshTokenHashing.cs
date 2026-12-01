using System.Security.Cryptography;
using System.Text;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class RefreshTokenHashing
{
    public static string CreateToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)).Replace('+', '-').Replace('/', '_').TrimEnd('=');

    public static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
