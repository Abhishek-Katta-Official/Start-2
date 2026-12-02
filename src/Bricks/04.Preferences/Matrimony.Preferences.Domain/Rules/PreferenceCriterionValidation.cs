using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceCriterionValidation
{
    public const int MaximumNotesLength = 500;

    public const decimal MaximumWeight = 100;

    public const int MaximumPriority = 99;

    public static IReadOnlyList<PreferenceIssue> ListIssues(PreferenceCriterion criterion, EffectivePreferenceField? field) =>
        field is null ? [Issue(criterion.FieldCode, "unknown_field", "is not a supported preference field")]
        : !field.IsAvailable ? [Issue(criterion.FieldCode, "field_disabled", $"{field.Label} is turned off, so it can't be changed")]
        : ListFieldIssues(criterion, field);

    public static PreferenceIssue Issue(string fieldCode, string code, string message, bool isBlocking = true) => new(fieldCode, $"preferences.{code}", message, isBlocking);

    private static IReadOnlyList<PreferenceIssue> ListFieldIssues(PreferenceCriterion criterion, EffectivePreferenceField field) =>
        new[]
        {
            !field.Modes.Contains(criterion.MatchMode) ? $"can't use {criterion.MatchMode}; allowed: {string.Join(", ", field.Modes)}" : null,
            !field.Operators.Contains(criterion.Operator) ? $"can't use {criterion.Operator}; allowed: {string.Join(", ", field.Operators)}" : null,
            criterion.Notes?.Length > MaximumNotesLength ? $"notes can be at most {MaximumNotesLength} characters" : null,
            criterion.Weight is < 0 or > MaximumWeight ? $"weight must be between 0 and {MaximumWeight}" : null,
            criterion.Priority is < 1 or > MaximumPriority ? $"priority must be between 1 and {MaximumPriority}" : null,
        }
        .Concat(criterion.IsNoPreference ? [] : ListValueIssues(criterion, field))
        .OfType<string>()
        .Select(message => Issue(criterion.FieldCode, "invalid_criteria", $"{field.Label} {message}"))
        .ToList();

    private static IEnumerable<string?> ListValueIssues(PreferenceCriterion criterion, EffectivePreferenceField field) =>
        PreferenceValueChecks.ListRangeProblems(criterion, field)
            .Concat(PreferenceValueChecks.ListValueProblems(criterion, field))
            .Append(PreferenceValueChecks.FindUnitProblem(criterion, field.Definition));
}
