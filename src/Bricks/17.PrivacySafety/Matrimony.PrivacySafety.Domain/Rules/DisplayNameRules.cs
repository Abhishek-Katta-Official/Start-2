namespace Matrimony.PrivacySafety.Domain.Rules;

public static class DisplayNameRules
{
    public const string Fallback = "Member";

    public static string? ReadRealName(string? name) =>
        string.IsNullOrWhiteSpace(name) || name.Trim() == Fallback ? null : name.Trim();

    public static string Choose(string? profileName, string? identityName) =>
        ReadRealName(profileName) ?? ReadRealName(identityName) ?? Fallback;
}
