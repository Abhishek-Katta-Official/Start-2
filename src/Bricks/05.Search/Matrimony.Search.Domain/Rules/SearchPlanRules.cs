using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SearchPlanRules
{
    public static (IReadOnlyList<SearchFilter> Usable, IReadOnlyList<string> Ignored) KeepUsable(IReadOnlyList<SearchFilter> filters, IReadOnlyList<EffectiveSearchField> fields)
    {
        var pruned = SearchFilterNormalizer.NormalizeAll(filters).Select(filter => Prune(filter, fields)).ToList();
        var checkedFilters = pruned.Select(filter => (Filter: filter, Issues: SearchFilterValidation.ListIssues([filter], fields))).ToList();
        return (checkedFilters.Where(item => item.Issues.Count == 0).Select(item => item.Filter).ToList(), checkedFilters.SelectMany(item => item.Issues).Select(issue => issue.Describe()).ToList());
    }

    public static IReadOnlyList<(SearchFieldDefinition Field, SearchFilter Filter)> Pair(IReadOnlyList<SearchFilter> filters) =>
        filters.Select(filter => (SearchFieldCatalogue.Find(filter.FieldCode)!, filter)).ToList();

    private static SearchFilter Prune(SearchFilter filter, IReadOnlyList<EffectiveSearchField> fields) =>
        SearchFilterValidation.Find(fields, filter.FieldCode) is { } field ? SearchFilterNormalizer.PruneToOptions(filter, field.Definition) : filter;
}
