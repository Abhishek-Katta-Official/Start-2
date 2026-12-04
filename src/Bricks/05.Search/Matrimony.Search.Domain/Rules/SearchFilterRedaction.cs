using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SearchFilterRedaction
{
    public const string HiddenValue = "(hidden)";

    public static IReadOnlyList<SearchFilter> Redact(IReadOnlyList<SearchFilter> filters, bool canSeeSensitive) =>
        canSeeSensitive ? filters : filters.Select(Redact).ToList();

    private static SearchFilter Redact(SearchFilter filter) =>
        SearchFieldCatalogue.Find(filter.FieldCode)?.IsSensitive == true ? filter with { Values = [HiddenValue], From = null, To = null } : filter;
}
