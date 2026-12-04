using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestErrors
{
    public static BusinessRuleException NotFound() => new("interest.not_found", "This interest no longer exists.");

    public static BusinessRuleException ConnectionNotFound() => new("interest.connection_not_found", "This connection no longer exists.");

    public static BusinessRuleException PolicyNotFound() => new("interest.policy_not_found", "This interest policy no longer exists.");

    public static BusinessRuleException Forbidden() => new("interest.forbidden", "You are not allowed to do this for this member.");

    public static BusinessRuleException NotAuthorized(string role) => new("interest.not_authorized", $"Only the {role} of this interest can do that.");

    public static BusinessRuleException NotAvailable() => new("interest.not_available", "This profile is not available for interests.");

    public static BusinessRuleException InvalidTransition(string status, string transition) =>
        new("interest.invalid_transition", $"This interest is {status} and can no longer be changed that way.", [$"status={status}", $"transition={transition}"]);

    public static BusinessRuleException Expired() => new("interest.expired", "This interest expired before it was answered.");

    public static BusinessRuleException ConcurrencyConflict() => new("interest.concurrency_conflict", "Someone else changed this interest at the same time. Reload and try again.");
}
