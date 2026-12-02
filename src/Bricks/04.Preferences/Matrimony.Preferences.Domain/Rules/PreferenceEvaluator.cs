using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceEvaluator
{
    public static PreferenceEvaluation Evaluate(IReadOnlyList<PreferenceCriterion> criteria, IReadOnlyList<EffectivePreferenceField> fields) =>
        new(
            PreferenceCompletion.Calculate(criteria, fields),
            criteria.SelectMany(criterion => ListCriterionIssues(criterion, fields))
                .Concat(PreferenceConflictDetection.List(criteria.Where(criterion => IsAvailable(criterion, fields)).ToList()))
                .Concat(PreferenceCompletion.ListMissingRequired(criteria, fields))
                .ToList());

    public static IReadOnlyList<PreferenceCriterion> ListPublishable(IReadOnlyList<PreferenceCriterion> criteria, IReadOnlyList<EffectivePreferenceField> fields) =>
        criteria.Where(criterion => IsAvailable(criterion, fields)).ToList();

    public static EffectivePreferenceField? FindField(IReadOnlyList<EffectivePreferenceField> fields, string fieldCode) =>
        fields.FirstOrDefault(field => string.Equals(field.Code, fieldCode, StringComparison.OrdinalIgnoreCase));

    private static IEnumerable<PreferenceIssue> ListCriterionIssues(PreferenceCriterion criterion, IReadOnlyList<EffectivePreferenceField> fields) =>
        FindField(fields, criterion.FieldCode) is { IsAvailable: false } field
            ? [PreferenceCriterionValidation.Issue(criterion.FieldCode, "field_disabled", $"{field.Label} is turned off; the saved value is kept but not used for matching", false)]
            : PreferenceCriterionValidation.ListIssues(criterion, FindField(fields, criterion.FieldCode));

    private static bool IsAvailable(PreferenceCriterion criterion, IReadOnlyList<EffectivePreferenceField> fields) =>
        FindField(fields, criterion.FieldCode)?.IsAvailable == true;
}
