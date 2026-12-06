using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class PrivacySafetyErrors
{
    public static BusinessRuleException Invalid(string reason, string message) => new($"privacy_safety.{reason}", message);

    public static BusinessRuleException NotFound() => new("privacy_safety.not_found", "This record does not exist or you can't see it.");

    public static BusinessRuleException Forbidden() => new("privacy_safety.forbidden", "You are not allowed to do this.");

    public static BusinessRuleException Conflict(string message) => new("privacy_safety.conflict", message);

    public static BusinessRuleException InvalidTransition(string from, string to) => new("privacy_safety.invalid_transition", $"A record that is {from} can't move to {to}.");
}
