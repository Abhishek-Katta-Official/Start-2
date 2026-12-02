using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceConflictDetection
{
    public static IReadOnlyList<PreferenceIssue> List(IReadOnlyList<PreferenceCriterion> criteria) =>
        criteria.Where(criterion => criterion.IsUsable)
            .GroupBy(criterion => criterion.FieldCode, StringComparer.OrdinalIgnoreCase)
            .SelectMany(ListFieldConflicts)
            .Concat(ListMissingParents(criteria))
            .ToList();

    private static IEnumerable<PreferenceIssue> ListFieldConflicts(IGrouping<string, PreferenceCriterion> group)
    {
        var mustHaves = group.Where(criterion => criterion.MatchMode == PreferenceMatchMode.MustHave && criterion.IsInclusive).ToList();
        var exclusions = group.Where(criterion => criterion.IsExclusion).ToList();
        return new[]
        {
            group.GroupBy(criterion => (criterion.MatchMode, criterion.IsExclusion)).Any(same => same.Count() > 1) ? Conflict(group.Key, "duplicate_criterion", "has the same importance chosen more than once; combine them") : null,
            mustHaves.Count > 1 && !PreferenceCriterionMath.ShareGround(mustHaves) ? Conflict(group.Key, "impossible_must_haves", "has must-have conditions that can never all be met") : null,
            mustHaves.Any(required => exclusions.Any(excluded => PreferenceCriterionMath.Overlap(required, excluded))) ? Conflict(group.Key, "must_have_excluded", "is both required and excluded") : null,
        }.OfType<PreferenceIssue>();
    }

    private static IEnumerable<PreferenceIssue> ListMissingParents(IReadOnlyList<PreferenceCriterion> criteria) =>
        criteria.Where(criterion => criterion.IsUsable && criterion.Values.Count > 0)
            .Select(criterion => (Criterion: criterion, Parent: PreferenceFieldCatalogue.Find(criterion.FieldCode)?.ParentCode))
            .Where(pair => pair.Parent is not null && !criteria.Any(other => other.IsUsable && other.IsInclusive && string.Equals(other.FieldCode, pair.Parent, StringComparison.OrdinalIgnoreCase) && other.Values.Count > 0))
            .Select(pair => Conflict(pair.Criterion.FieldCode, "parent_missing", $"needs a {PreferenceFieldCatalogue.Find(pair.Parent)?.Label ?? pair.Parent} preference first"));

    private static PreferenceIssue Conflict(string fieldCode, string code, string message) =>
        PreferenceCriterionValidation.Issue(fieldCode, code, $"{PreferenceFieldCatalogue.Find(fieldCode)?.Label ?? fieldCode} {message}");
}
