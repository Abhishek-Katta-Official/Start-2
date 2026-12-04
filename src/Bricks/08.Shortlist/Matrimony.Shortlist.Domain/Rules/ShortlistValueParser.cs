using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistValueParser
{
    public static TValue Parse<TValue>(string? value, TValue fallback)
        where TValue : struct, Enum =>
        string.IsNullOrWhiteSpace(value) ? fallback
        : Enum.TryParse<TValue>(value.Replace("_", string.Empty).Trim(), ignoreCase: true, out var parsed) && Enum.IsDefined(parsed) ? parsed
        : throw new BusinessRuleException("shortlist.invalid_value", $"\"{value}\" is not a valid {typeof(TValue).Name}.");

    public static TValue? ParseOptional<TValue>(string? value)
        where TValue : struct, Enum =>
        string.IsNullOrWhiteSpace(value) ? null : Parse(value, default(TValue));
}
