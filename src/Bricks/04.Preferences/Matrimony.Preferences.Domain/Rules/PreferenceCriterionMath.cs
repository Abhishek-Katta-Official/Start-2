using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceCriterionMath
{
    public static bool IsRange(PreferenceCriterion criterion) => criterion.Values.Count == 0 && (criterion.Minimum is not null || criterion.Maximum is not null);

    public static bool Overlap(PreferenceCriterion first, PreferenceCriterion second) =>
        IsRange(first) && IsRange(second)
            ? Lower(first) <= Upper(second) && Lower(second) <= Upper(first)
            : !IsRange(first) && !IsRange(second) && first.Values.Intersect(second.Values, StringComparer.OrdinalIgnoreCase).Any();

    public static bool Contains(PreferenceCriterion outer, PreferenceCriterion inner) =>
        IsRange(outer) && IsRange(inner)
            ? Lower(outer) <= Lower(inner) && Upper(outer) >= Upper(inner)
            : !IsRange(outer) && !IsRange(inner) && inner.Values.All(value => outer.Values.Contains(value, StringComparer.OrdinalIgnoreCase));

    public static bool ShareGround(IReadOnlyList<PreferenceCriterion> criteria) =>
        criteria.All(IsRange)
            ? criteria.Max(Lower) <= criteria.Min(Upper)
            : !criteria.All(criterion => !IsRange(criterion)) || criteria.Skip(1).Aggregate(criteria[0].Values.AsEnumerable(), (common, next) => common.Intersect(next.Values, StringComparer.OrdinalIgnoreCase)).Any();

    public static string Signature(PreferenceCriterion criterion) =>
        string.Join('|', criterion.FieldCode, criterion.MatchMode, criterion.Operator, string.Join(',', criterion.Values), criterion.Minimum, criterion.Maximum, criterion.Unit, criterion.Weight, criterion.Priority, criterion.IsEnabled, criterion.IsNegotiable, criterion.IsNoPreference, criterion.Notes);

    private static decimal Lower(PreferenceCriterion criterion) => criterion.Minimum ?? decimal.MinValue;

    private static decimal Upper(PreferenceCriterion criterion) => criterion.Maximum ?? decimal.MaxValue;
}
