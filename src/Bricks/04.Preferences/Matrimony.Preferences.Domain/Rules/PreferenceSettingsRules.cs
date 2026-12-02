using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceSettingsRules
{
    public const int MaximumNameLength = 100;

    public const int MaximumDescriptionLength = 500;

    public static PreferenceSettings EnsureValid(PreferenceSettings settings) =>
        settings.Name.Length is 0 or > MaximumNameLength ? throw PreferenceErrors.InvalidSettings($"The name must be 1 to {MaximumNameLength} characters.")
        : settings.Description?.Length > MaximumDescriptionLength ? throw PreferenceErrors.InvalidSettings($"The description can be at most {MaximumDescriptionLength} characters.")
        : settings.EffectiveFrom >= settings.EffectiveTo ? throw PreferenceErrors.InvalidSettings("The start date must be before the end date.")
        : settings;
}
