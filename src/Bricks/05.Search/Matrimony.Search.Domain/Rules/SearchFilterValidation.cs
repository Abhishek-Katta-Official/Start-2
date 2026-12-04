using Matrimony.Search.Domain.Values;
using static Matrimony.Search.Domain.Rules.SearchErrors;

namespace Matrimony.Search.Domain.Rules;

public static class SearchFilterValidation
{
    public static IReadOnlyList<SearchIssue> ListIssues(IReadOnlyList<SearchFilter> filters, IReadOnlyList<EffectiveSearchField> fields)
    {
        var issues = filters.SelectMany(filter => Check(filter, Find(fields, filter.FieldCode))).ToList();
        return issues.Count > 0 ? issues : SearchContradictionRules.ListIssues(filters);
    }

    public static void EnsureValid(IReadOnlyList<SearchFilter> filters, IReadOnlyList<EffectiveSearchField> fields)
    {
        var issues = ListIssues(filters, fields);
        if (issues.Count > 0) throw Rejected(issues);
    }

    public static EffectiveSearchField? Find(IReadOnlyList<EffectiveSearchField> fields, string fieldCode) =>
        fields.FirstOrDefault(field => string.Equals(field.Code, fieldCode, StringComparison.OrdinalIgnoreCase));

    private static IEnumerable<SearchIssue> Check(SearchFilter filter, EffectiveSearchField? field) =>
        field is null ? [new SearchIssue(filter.FieldCode, InvalidFilter, "is not a searchable field.")]
        : !field.CanFilter ? [new SearchIssue(filter.FieldCode, FieldDisabled, $"{field.Label} is turned off for searching.")]
        : !field.Operators.Contains(filter.Operator) ? [new SearchIssue(filter.FieldCode, InvalidOperator, $"{field.Label} can't use {filter.Operator}. Allowed: {string.Join(", ", field.Operators)}.")]
        : SearchValueChecks.ListIssues(filter, field);
}
