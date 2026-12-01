using System.Text.RegularExpressions;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Rules;

public static partial class RoleRules
{
    public static string NormalizeCode(string code)
    {
        var normalized = CodeSeparator().Replace(code.Trim().ToUpperInvariant(), "_");
        return CodePattern().IsMatch(normalized)
            ? normalized
            : throw new BusinessRuleException("identity.role_code_invalid", "Use 2–80 letters, digits or underscores for the role code.");
    }

    public static string RequireName(string name) =>
        name.Trim() is { Length: >= 2 and <= 120 } trimmed
            ? trimmed
            : throw new BusinessRuleException("identity.role_name_invalid", "The role name must be 2–120 characters.");

    [GeneratedRegex("[^A-Z0-9]+")]
    private static partial Regex CodeSeparator();

    [GeneratedRegex("^[A-Z][A-Z0-9_]{1,79}$")]
    private static partial Regex CodePattern();
}
