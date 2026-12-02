using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceMatchRules
{
    public static IReadOnlyList<MatchPreferenceExclusion> ListExclusions(IReadOnlyList<PreferenceCriterion> published) =>
        published.Where(criterion => criterion.IsExclusion && criterion.Values.Count > 0)
            .Select(criterion => new MatchPreferenceExclusion(criterion.FieldCode, criterion.Values))
            .ToList();

    public static IReadOnlyList<string> ListPassWhenUnknown(IReadOnlyList<string> mustHaves) =>
        PreferenceFieldCodes.MustHaveCriterionOfField
            .Where(pair => mustHaves.Contains(pair.Value, StringComparer.OrdinalIgnoreCase) && PreferenceFieldCatalogue.Find(pair.Key)?.UnknownPolicy != UnknownDataPolicy.Fail)
            .Select(pair => pair.Value)
            .ToList();

    public static IReadOnlyList<PreferenceCriterion> MergeTemplate(IReadOnlyList<PreferenceCriterion> current, IReadOnlyList<PreferenceCriterion> template) =>
        [.. current, .. template.Where(candidate => current.All(existing => !string.Equals(existing.FieldCode, candidate.FieldCode, StringComparison.OrdinalIgnoreCase))).Select(candidate => candidate with { Id = Guid.CreateVersion7() })];
}
