namespace Matrimony.Matching.Domain.Evaluation;

public static class DisclosureRules
{
    public const string NotDisclosedValue = "NotDisclosed";

    private static readonly IReadOnlyList<string> WithheldValues = [NotDisclosedValue, "PreferNotToSay", "Prefer not to say", "Undisclosed"];

    public static bool IsNotDisclosed(string? value) =>
        value is not null && WithheldValues.Any(withheld => string.Equals(withheld, value.Trim(), StringComparison.OrdinalIgnoreCase));
}
