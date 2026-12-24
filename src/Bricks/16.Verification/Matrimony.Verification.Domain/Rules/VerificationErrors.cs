using Matrimony.SharedKernel;

namespace Matrimony.Verification.Domain.Rules;

public static class VerificationErrors
{
    public static BusinessRuleException Invalid(string reason, string message) => new($"verification.{reason}", message);

    public static BusinessRuleException NotFound() => new("verification.not_found", "This check does not exist or you can't see it.");

    public static BusinessRuleException Conflict(string message) => new("verification.conflict", message);

    public static BusinessRuleException ReviewerConflict(string message) => new("verification.reviewer_conflict", message);

    public static BusinessRuleException InvalidTransition(string from, string to) => new("verification.invalid_transition", $"A check that is {from} can't move to {to}.");
}
