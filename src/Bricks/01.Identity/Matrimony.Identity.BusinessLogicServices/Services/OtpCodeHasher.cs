using System.Security.Cryptography;
using System.Text;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public static class OtpCodeHasher
{
    public static string Hash(Guid challengeId, string code) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{challengeId:N}:{code}")));

    public static bool Matches(Guid challengeId, string code, string expectedHash) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(Hash(challengeId, code)),
            Encoding.UTF8.GetBytes(expectedHash));

    public static string GenerateCode() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}
