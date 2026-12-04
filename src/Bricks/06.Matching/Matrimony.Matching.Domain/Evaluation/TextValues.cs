namespace Matrimony.Matching.Domain.Evaluation;

public static class TextValues
{
    public static bool ContainsValue(this IReadOnlyList<string> values, string? value) =>
        value is not null && values.Any(item => string.Equals(item.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase));
}
