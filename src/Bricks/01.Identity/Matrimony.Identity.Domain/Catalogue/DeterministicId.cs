using System.Security.Cryptography;
using System.Text;

namespace Matrimony.Identity.Domain.Catalogue;

public static class DeterministicId
{
    public static Guid From(string kind, string code) =>
        new(SHA256.HashData(Encoding.UTF8.GetBytes($"identity:{kind}:{code}")).AsSpan(0, 16));
}
