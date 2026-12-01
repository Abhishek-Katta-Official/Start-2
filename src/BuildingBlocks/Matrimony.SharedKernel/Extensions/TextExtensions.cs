namespace Matrimony.SharedKernel.Extensions;

public static class TextExtensions
{
    public static string? TrimToNull(this string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static bool IsBlank(this string? value) => string.IsNullOrWhiteSpace(value);

    public static List<string> CleanDistinct(this IEnumerable<string>? values) =>
        values?.Select(value => value.TrimToNull()).OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? [];

    public static bool ContainsIgnoringCase(this IEnumerable<string>? values, string? candidate) =>
        candidate is not null && values is not null && values.Contains(candidate, StringComparer.OrdinalIgnoreCase);
}
