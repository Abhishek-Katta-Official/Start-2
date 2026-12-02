using System.Security.Cryptography;
using System.Text;
using Matrimony.Member.Domain.Rules;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public static class InvitationCodes
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string Generate() => RandomNumberGenerator.GetString(Alphabet, 10);

    public static string Hash(string? code) =>
        string.IsNullOrWhiteSpace(code) ? throw LinkErrors.InvitationInvalid() :
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code.Trim().ToUpperInvariant().Replace("-", string.Empty))));
}
