using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceFieldGuardrails
{
    public const int MaximumLabelLength = 150;

    public const int MaximumHelpLength = 500;

    public static IReadOnlyList<string> ListViolations(EffectivePreferenceField parent, PreferenceFieldOverride setting) =>
        new[]
        {
            parent.Definition.IsSystem && (setting.Enabled == false || setting.Visible == false) ? "is a platform field and must stay on" : null,
            parent.IsLockedOff && (setting.Enabled == true || setting.Visible == true) ? "was turned off at a higher level and cannot be turned on here" : null,
            parent.Required && setting.Required == false ? "is required at a higher level and cannot be made optional here" : null,
            setting.Required == true && (setting.Enabled == false || setting.Visible == false) ? "cannot be required and turned off at the same time" : null,
            setting.Searchable == true && !parent.Searchable ? "cannot be made searchable here" : null,
            setting.Scorable == true && !parent.Scorable ? "cannot be used for scoring here" : null,
            setting.Modes?.Except(parent.Modes).Any() == true ? $"can only allow these match modes: {string.Join(", ", parent.Modes)}" : null,
            setting.Operators?.Except(parent.Operators).Any() == true ? $"can only allow these operators: {string.Join(", ", parent.Operators)}" : null,
            setting.DefaultMode is { } mode && !(setting.Modes is { Count: > 0 } modes ? modes : parent.Modes).Contains(mode) ? "has a default match mode that is not allowed" : null,
            !parent.Definition.HasNumericRange && (setting.MinValue ?? setting.MaxValue) is not null ? "is not numeric, so it cannot have a minimum or maximum" : null,
            setting.MinValue > setting.MaxValue ? "has a minimum greater than its maximum" : null,
            setting.MinValue < parent.MinValue || setting.MaxValue > parent.MaxValue ? $"must stay within {parent.MinValue:0.##}-{parent.MaxValue:0.##}" : null,
            setting.Label?.Length > MaximumLabelLength || setting.HelpText?.Length > MaximumHelpLength ? $"label can be at most {MaximumLabelLength} and help text {MaximumHelpLength} characters" : null,
        }
        .OfType<string>()
        .Select(message => $"{parent.Code}: {parent.Label} {message}.")
        .ToList();
}
