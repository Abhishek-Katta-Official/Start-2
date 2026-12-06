using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public static class TextLimits
{
    public const int NoteLength = 2000;

    public const int ReasonCodeLength = 60;

    public static string Require(string? value, int maximumLength, string fieldName) =>
        value.TrimToNull() is { } text && text.Length <= maximumLength ? text : throw Invalid(maximumLength, fieldName);

    public static string? Optional(string? value, int maximumLength, string fieldName) =>
        value.TrimToNull() is not { } text ? null : text.Length <= maximumLength ? text : throw Invalid(maximumLength, fieldName);

    private static Exception Invalid(int maximumLength, string fieldName) =>
        PrivacySafetyErrors.Invalid("invalid_text", $"{fieldName} must have 1 to {maximumLength} characters.");
}
