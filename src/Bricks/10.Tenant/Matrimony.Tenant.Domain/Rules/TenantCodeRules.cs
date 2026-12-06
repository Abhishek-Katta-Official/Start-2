using System.Text.RegularExpressions;

namespace Matrimony.Tenant.Domain.Rules;

public static partial class TenantCodeRules
{
    public const int MaximumLength = 16;

    public static string Normalize(string? code) =>
        (code ?? string.Empty).Trim().ToUpperInvariant() is var normalized && CodePattern().IsMatch(normalized)
            ? normalized
            : throw TenantErrors.CodeInvalid();

    [GeneratedRegex("^[A-Z0-9][A-Z0-9-]{2,15}$")]
    private static partial Regex CodePattern();
}
