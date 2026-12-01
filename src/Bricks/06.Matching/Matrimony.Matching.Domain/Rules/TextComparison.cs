using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Matching.Domain.Rules;

public static class TextComparison
{
    public static bool AreSame(string? first, string? second) =>
        !first.IsBlank() && !second.IsBlank() && string.Equals(first!.Trim(), second!.Trim(), StringComparison.OrdinalIgnoreCase);

    public static bool AreDifferent(string? first, string? second) =>
        !first.IsBlank() && !second.IsBlank() && !AreSame(first, second);
}
