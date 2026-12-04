using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SearchContradictionRules
{
    public static IReadOnlyList<SearchIssue> ListIssues(IReadOnlyList<SearchFilter> filters) =>
        filters
            .GroupBy(filter => filter.FieldCode, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1 && IsContradictory(group.ToList()))
            .Select(group => new SearchIssue(group.Key, SearchErrors.ContradictoryFilters, "has filters that contradict each other, so nothing could match."))
            .ToList();

    public static bool IsContradictory(IReadOnlyList<SearchFilter> filters) =>
        HasEmptyRange(filters) || HasEmptyValueSet(filters) || (filters.Any(filter => filter.Operator == SearchOperator.Exists) && filters.Any(filter => filter.Operator == SearchOperator.NotExists));

    private static bool HasEmptyRange(IReadOnlyList<SearchFilter> filters)
    {
        var bounded = filters.Where(filter => filter.From is not null || filter.To is not null).ToList();
        return bounded.Count > 1 && bounded.Max(LowerBound) > bounded.Min(UpperBound);
    }

    private static bool HasEmptyValueSet(IReadOnlyList<SearchFilter> filters)
    {
        var positives = filters.Where(filter => filter.IsPositive && filter.From is null).Select(filter => filter.Values).ToList();
        var excluded = filters.Where(filter => filter.IsNegative).SelectMany(filter => filter.Values).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return positives.Count > 0 && !positives.Aggregate((IEnumerable<string>)positives[0], (common, values) => common.Intersect(values, StringComparer.OrdinalIgnoreCase)).Any(value => !excluded.Contains(value));
    }

    private static decimal LowerBound(SearchFilter filter) => filter.Operator switch
    {
        SearchOperator.GreaterThan => (filter.From ?? decimal.MinValue) + 1,
        SearchOperator.LessThan => decimal.MinValue,
        _ => filter.From ?? decimal.MinValue,
    };

    private static decimal UpperBound(SearchFilter filter) => filter.Operator switch
    {
        SearchOperator.LessThan => (filter.To ?? decimal.MaxValue) - 1,
        SearchOperator.GreaterThan => decimal.MaxValue,
        SearchOperator.Equals => filter.From ?? decimal.MaxValue,
        _ => filter.To ?? decimal.MaxValue,
    };
}
