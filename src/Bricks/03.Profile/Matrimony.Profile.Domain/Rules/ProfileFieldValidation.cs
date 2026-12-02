using System.Text.RegularExpressions;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileFieldValidation
{
    public static readonly TimeSpan PatternTimeout = TimeSpan.FromMilliseconds(100);

    public static IReadOnlyDictionary<string, object?> ReadValues(MemberProfile profile, IEnumerable<EffectiveProfileField> fields) =>
        fields.ToDictionary(field => field.Code, field => field.Definition.Read(profile));

    public static IReadOnlyList<string> ListErrors(IReadOnlyList<EffectiveProfileField> fields, IReadOnlyDictionary<string, object?> before, IReadOnlyDictionary<string, object?> after, bool canEditLockedFields) =>
        fields
            .Where(field => after.ContainsKey(field.Code))
            .SelectMany(field => ListFieldErrors(field, before.GetValueOrDefault(field.Code), after[field.Code], canEditLockedFields))
            .ToList();

    private static IEnumerable<string> ListFieldErrors(EffectiveProfileField field, object? before, object? after, bool canEditLockedFields) =>
        new[]
        {
            !canEditLockedFields && !Equals(before, after) && !(field.Visible && field.Editable) ? "cannot be changed" : null,
            ProfileFieldValues.ToNumber(after) is { } number && (number < field.MinValue || number > field.MaxValue) ? $"must be between {field.MinValue?.ToString() ?? "any"} and {field.MaxValue?.ToString() ?? "any"}" : null,
            after is string text && (text.Length < field.MinLength || text.Length > field.MaxLength) ? $"must be {field.MinLength ?? 0} to {field.MaxLength} characters long" : null,
            after is string value && field.Pattern is { } pattern && !Regex.IsMatch(value, pattern, RegexOptions.None, PatternTimeout) ? "is not in the expected format" : null,
        }
        .OfType<string>()
        .Select(message => $"{field.Code}: {field.Label} {message}.");
}
