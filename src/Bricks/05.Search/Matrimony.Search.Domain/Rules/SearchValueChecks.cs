using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using static Matrimony.Search.Domain.Rules.SearchErrors;

namespace Matrimony.Search.Domain.Rules;

public static class SearchValueChecks
{
    public const int MaximumValues = 25;

    public const int MaximumValueLength = 100;

    public const int MinimumContainsLength = 2;

    public static IEnumerable<SearchIssue> ListIssues(SearchFilter filter, EffectiveSearchField field) =>
        SearchOperatorSets.IsPresenceCheck(filter.Operator) ? []
        : field.Definition.IsNumeric ? ListNumberIssues(filter, field)
        : ListValueIssues(filter, field);

    private static IEnumerable<SearchIssue> ListValueIssues(SearchFilter filter, EffectiveSearchField field) =>
        new[]
        {
            filter.Values.Count == 0 ? Issue(filter, InvalidValue, "needs at least one value.") : null,
            filter.Operator is SearchOperator.Equals or SearchOperator.NotEquals && filter.Values.Count > 1 ? Issue(filter, InvalidValue, "takes exactly one value. Use In for several.") : null,
            filter.Values.Count > MaximumValues ? Issue(filter, InvalidValue, $"can have at most {MaximumValues} values.") : null,
            filter.Values.Any(value => value.Length > MaximumValueLength) ? Issue(filter, InvalidValue, $"values can be at most {MaximumValueLength} characters.") : null,
            filter.Operator == SearchOperator.Contains && filter.Values.Any(value => value.Length < MinimumContainsLength) ? Issue(filter, InvalidValue, $"needs at least {MinimumContainsLength} characters to search inside values.") : null,
            field.Definition.HasFixedOptions && filter.Values.Except(field.Definition.Options!).Any() ? Issue(filter, InvalidValue, $"has values that are not allowed: {string.Join(", ", filter.Values.Except(field.Definition.Options!))}.") : null,
        }
        .OfType<SearchIssue>();

    private static IEnumerable<SearchIssue> ListNumberIssues(SearchFilter filter, EffectiveSearchField field) =>
        new[]
        {
            NeedsFrom(filter.Operator) && filter.From is null ? Issue(filter, InvalidValue, "needs a starting value.") : null,
            NeedsTo(filter.Operator) && filter.To is null ? Issue(filter, InvalidValue, "needs an ending value.") : null,
            filter.From > filter.To ? Issue(filter, InvalidRange, "starts after it ends.") : null,
            IsFraction(filter.From) || IsFraction(filter.To) ? Issue(filter, InvalidValue, "takes whole numbers only.") : null,
            IsOutside(filter.From, field) || IsOutside(filter.To, field) ? Issue(filter, InvalidRange, $"must stay within {field.MinValue:0}-{field.MaxValue:0}.") : null,
        }
        .OfType<SearchIssue>();

    private static bool NeedsFrom(SearchOperator op) => op is SearchOperator.Between or SearchOperator.GreaterThan or SearchOperator.Equals;

    private static bool NeedsTo(SearchOperator op) => op is SearchOperator.Between or SearchOperator.LessThan;

    private static bool IsFraction(decimal? value) => value is { } number && number != decimal.Truncate(number);

    private static bool IsOutside(decimal? value, EffectiveSearchField field) => value < field.MinValue || value > field.MaxValue;

    private static SearchIssue Issue(SearchFilter filter, string code, string message) => new(filter.FieldCode, code, message);
}
