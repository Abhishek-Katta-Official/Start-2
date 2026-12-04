using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public static class SearchEnumParser
{
    public static TEnum Parse<TEnum>(string? value, TEnum fallback, string code, string label)
        where TEnum : struct, Enum =>
        string.IsNullOrWhiteSpace(value) ? fallback
        : Enum.TryParse<TEnum>(Compact(value), ignoreCase: true, out var parsed) && Enum.IsDefined(parsed) ? parsed
        : throw new BusinessRuleException(code, $"{label} must be one of: {string.Join(", ", Enum.GetNames<TEnum>())}.");

    public static SearchMode ParseMode(string? value) => Parse(value, SearchMode.Basic, "search.invalid_mode", "Search mode");

    public static SearchSort ParseSort(string? value) => Parse(value, SearchSort.RecentlyUpdated, "search.invalid_sort", "Sort");

    public static AlertFrequency ParseFrequency(string? value) => Parse(value, AlertFrequency.None, "search.invalid_saved_search", "Alert frequency");

    public static SearchConfigurationScope ParseScope(string? value) => Parse(value, SearchConfigurationScope.Platform, "search.configuration_rejected", "Scope");

    public static SearchOperator ParseOperator(string? value, SearchOperator fallback) => Parse(value, fallback, SearchErrors.InvalidOperator, "Operator");

    private static string Compact(string value) => value.Replace("_", string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty);
}
