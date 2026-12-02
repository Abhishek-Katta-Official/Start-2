using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceCompletion
{
    public static int Calculate(IReadOnlyList<PreferenceCriterion> criteria, IReadOnlyList<EffectivePreferenceField> fields)
    {
        var available = fields.Where(field => field.IsAvailable).ToList();
        var sections = PreferenceSectionCatalogue.All.Where(section => section.Weight > 0 && available.Any(field => field.Definition.Section == section.Code)).ToList();
        var answered = sections.Where(section => IsAnswered(section, criteria, available)).ToList();
        var denominator = sections.Where(section => section.IsRequiredForCompletion).Sum(section => section.Weight) + answered.Where(section => !section.IsRequiredForCompletion).Sum(section => section.Weight);
        return denominator == 0 ? 0 : (int)Math.Round(100m * answered.Sum(section => section.Weight) / denominator);
    }

    public static IReadOnlyList<PreferenceIssue> ListMissingRequired(IReadOnlyList<PreferenceCriterion> criteria, IReadOnlyList<EffectivePreferenceField> fields) =>
        fields.Where(field => field.IsAvailable && field.Required && !IsFieldAnswered(field.Code, criteria))
            .Select(field => PreferenceCriterionValidation.Issue(field.Code, "required", $"{field.Label} is required before activation; choose a value or No preference"))
            .ToList();

    private static bool IsAnswered(PreferenceSectionDefinition section, IReadOnlyList<PreferenceCriterion> criteria, IReadOnlyList<EffectivePreferenceField> available)
    {
        var sectionFields = available.Where(field => field.Definition.Section == section.Code).ToList();
        return sectionFields.Any(field => IsFieldAnswered(field.Code, criteria))
            && sectionFields.Where(field => field.Required).All(field => IsFieldAnswered(field.Code, criteria));
    }

    private static bool IsFieldAnswered(string fieldCode, IReadOnlyList<PreferenceCriterion> criteria) =>
        criteria.Any(criterion => criterion.IsAnswered && string.Equals(criterion.FieldCode, fieldCode, StringComparison.OrdinalIgnoreCase));
}
