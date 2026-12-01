using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Rules;

public static class EngagementSettingsRules
{
    public static int EnsureBetween(int value, int lowest, int highest, string label) =>
        value >= lowest && value <= highest
            ? value
            : throw new BusinessRuleException("interest.invalid_setting", $"{label} must be between {lowest} and {highest}.");
}
