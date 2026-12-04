using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SearchFilterNormalizer
{
    public static SearchFilter Normalize(SearchFilter filter) =>
        filter with
        {
            FieldCode = filter.FieldCode.Trim().ToUpperInvariant(),
            Values = NormalizeValues(SearchFieldCatalogue.Find(filter.FieldCode), filter.Values),
        };

    public static IReadOnlyList<SearchFilter> NormalizeAll(IEnumerable<SearchFilter> filters) => filters.Select(Normalize).ToList();

    public static SearchFilter PruneToOptions(SearchFilter filter, SearchFieldDefinition field) =>
        field.HasFixedOptions ? filter with { Values = filter.Values.Where(value => field.Options!.Contains(value)).ToList() } : filter;

    private static IReadOnlyList<string> NormalizeValues(SearchFieldDefinition? field, IReadOnlyList<string>? values) =>
        (values ?? [])
            .Select(value => value?.Trim() ?? string.Empty)
            .Where(value => value.Length > 0)
            .Select(value => Canonicalize(field, value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static string Canonicalize(SearchFieldDefinition? field, string value) =>
        field?.DataType == SearchDataType.Boolean
            ? value.ToLowerInvariant()
            : field?.Options?.FirstOrDefault(option => string.Equals(option, value, StringComparison.OrdinalIgnoreCase)) ?? value;
}
