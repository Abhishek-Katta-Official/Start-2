using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SearchFieldGuardrails
{
    public const int MaximumLabelLength = 150;

    public const int MaximumHelpLength = 500;

    public static IReadOnlyList<string> ListViolations(EffectiveSearchField parent, SearchFieldOverride setting, bool isPlatform) =>
        new[]
        {
            !isPlatform && !parent.IsEnabled && setting.Enabled == true && !parent.Definition.IsSensitive ? "was turned off at a higher level and cannot be turned on here" : null,
            !parent.IsVisible && setting.Visible == true ? "was hidden at a higher level and cannot be shown here" : null,
            !isPlatform && parent.Definition.IsSensitive && setting.Enabled == true && !parent.IsEnabled ? "is sensitive and can only be switched on by the platform" : null,
            setting.Operators?.Except(parent.Operators).Any() == true ? $"can only allow these operators: {string.Join(", ", parent.Operators)}" : null,
            !parent.Definition.IsNumeric && (setting.MinValue ?? setting.MaxValue) is not null ? "is not numeric, so it cannot have a minimum or maximum" : null,
            setting.MinValue > setting.MaxValue ? "has a minimum greater than its maximum" : null,
            setting.MinValue < parent.MinValue || setting.MaxValue > parent.MaxValue ? $"must stay within {parent.MinValue:0.##}-{parent.MaxValue:0.##}" : null,
            setting.Label?.Length > MaximumLabelLength || setting.HelpText?.Length > MaximumHelpLength ? $"label can be at most {MaximumLabelLength} and help text {MaximumHelpLength} characters" : null,
        }
        .OfType<string>()
        .Select(message => $"{parent.Code}: {parent.Label} {message}.")
        .ToList();
}
