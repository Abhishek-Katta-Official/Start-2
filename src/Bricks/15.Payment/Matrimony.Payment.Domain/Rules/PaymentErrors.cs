using Matrimony.SharedKernel;

namespace Matrimony.Payment.Domain.Rules;

public static class PaymentErrors
{
    public static BusinessRuleException Invalid(string reason, string message) => new($"payment.{reason}", message);

    public static BusinessRuleException NotFound() => new("payment.not_found", "This payment does not exist or you can't see it.");

    public static BusinessRuleException InvalidTransition(string from, string to) => new("payment.invalid_transition", $"A payment that is {from} can't become {to}.");

    public static BusinessRuleException Conflict(string message) => new("payment.conflict", message);
}
