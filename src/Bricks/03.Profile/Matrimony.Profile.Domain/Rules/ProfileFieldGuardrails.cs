using System.Text.RegularExpressions;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileFieldGuardrails
{
    public const int MaximumPatternLength = 200;

    public static IReadOnlyList<string> ListViolations(EffectiveProfileField parent, ProfileFieldOverride setting) =>
        new[]
        {
            parent.Definition.IsProtected && (setting.Visible == false || setting.Editable == false) ? "is protected by the platform and must stay visible and editable" : null,
            !parent.Definition.AllowsPublic && setting.PubliclyVisible == true ? "is private by platform policy and cannot be shown to other members" : null,
            !parent.Editable && setting.Editable == true ? "was made read-only at a higher level and cannot be made editable here" : null,
            parent.Required && setting.Required == false ? "is required at a higher level and cannot be made optional here" : null,
            !parent.Definition.HasNumericRange && (setting.MinValue ?? setting.MaxValue) is not null ? "is not numeric, so it cannot have a minimum or maximum value" : null,
            !parent.Definition.HasTextLength && (setting.MinLength ?? setting.MaxLength ?? (object?)setting.Pattern) is not null ? "is not text, so it cannot have a length or pattern rule" : null,
            setting.MinValue > setting.MaxValue || setting.MinLength > setting.MaxLength || setting.MinLength < 0 ? "has a minimum greater than its maximum" : null,
            parent.Definition.MinValue > setting.MinValue || parent.Definition.MaxValue < setting.MaxValue ? $"must stay within the platform range {parent.Definition.MinValue}-{parent.Definition.MaxValue}" : null,
            setting.MaxLength > parent.Definition.MaxLength ? $"cannot be longer than the platform limit of {parent.Definition.MaxLength} characters" : null,
            setting.Pattern is { } pattern && !IsSafePattern(pattern) ? $"has a pattern that is not a valid regular expression of at most {MaximumPatternLength} characters" : null,
        }
        .OfType<string>()
        .Select(message => $"{parent.Code}: {parent.Label} {message}.")
        .ToList();

    private static bool IsSafePattern(string pattern)
    {
        try
        {
            return pattern.Length <= MaximumPatternLength && new Regex(pattern, RegexOptions.None, ProfileFieldValidation.PatternTimeout) is not null;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
