using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistSettingsRules
{
    public static int EnsureBetween(int value, int minimum, int maximum, string label) =>
        value >= minimum && value <= maximum
            ? value
            : throw new BusinessRuleException("shortlist.invalid_limit", $"{label} must be between {minimum} and {maximum}.");
}
