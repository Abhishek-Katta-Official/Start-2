using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SearchConfigurationValidator
{
    public static void Ensure(IReadOnlyList<SearchFieldOverride> overrides, IReadOnlyList<EffectiveSearchField> parent, bool isPlatform)
    {
        var violations = overrides.SelectMany(setting => ListViolations(setting, parent, isPlatform)).Concat(ListDuplicates(overrides)).ToList();
        if (violations.Count > 0) throw SearchErrors.ConfigurationRejected(violations);
    }

    private static IEnumerable<string> ListViolations(SearchFieldOverride setting, IReadOnlyList<EffectiveSearchField> parent, bool isPlatform) =>
        SearchFilterValidation.Find(parent, setting.FieldCode) is { } field
            ? SearchFieldGuardrails.ListViolations(field, setting, isPlatform)
            : [$"{setting.FieldCode} is not a search field."];

    private static IEnumerable<string> ListDuplicates(IReadOnlyList<SearchFieldOverride> overrides) =>
        overrides.GroupBy(setting => setting.FieldCode, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => $"{group.Key} is listed more than once.");
}
