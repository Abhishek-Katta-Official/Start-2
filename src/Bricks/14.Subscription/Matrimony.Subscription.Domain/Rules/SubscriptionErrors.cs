using Matrimony.SharedKernel;

namespace Matrimony.Subscription.Domain.Rules;

public static class SubscriptionErrors
{
    public static BusinessRuleException Invalid(string reason, string message) => new($"subscription.{reason}", message);

    public static BusinessRuleException NotFound() => new("subscription.not_found", "This subscription does not exist or you can't see it.");

    public static BusinessRuleException UnknownPlan() => new("subscription.unknown_plan", "Choose one of the listed plans.");

    public static BusinessRuleException InvalidTransition(string from, string to) => new("subscription.invalid_transition", $"A subscription that is {from} can't become {to}.");

    public static BusinessRuleException Conflict(string message) => new("subscription.conflict", message);
}
