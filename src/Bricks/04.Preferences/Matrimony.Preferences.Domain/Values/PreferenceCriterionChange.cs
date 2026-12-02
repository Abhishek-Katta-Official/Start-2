namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceCriterionChange(string FieldCode, PreferenceCriterion? Before, PreferenceCriterion? After);
