using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Values;

namespace Matrimony.Payment.Domain.Rules;

public static class PaymentOrderRules
{
    public static readonly TimeSpan CheckoutLifetime = TimeSpan.FromMinutes(30);

    public const long MaximumAmountMinorUnits = 10_000_000_00;

    public static void EnsureValid(PaymentOrderOpening opening)
    {
        if (opening.AmountMinorUnits is <= 0 or > MaximumAmountMinorUnits) throw PaymentErrors.Invalid("invalid_amount", "A payment amount must be more than zero and within the allowed maximum, in minor units.");
        if (opening.Currency.Trim().Length != 3) throw PaymentErrors.Invalid("invalid_currency", "Use a three-letter ISO currency code.");
        if (string.IsNullOrWhiteSpace(opening.Purpose) || string.IsNullOrWhiteSpace(opening.IdempotencyKey) || opening.IdempotencyKey.Length > 100) throw PaymentErrors.Invalid("invalid_order", "A payment order needs a purpose and an idempotency key of at most 100 characters.");
    }

    public static bool IsOpen(PaymentOrderStatus status) => status is PaymentOrderStatus.Created or PaymentOrderStatus.Pending;

    public static bool IsFinal(PaymentOrderStatus status) => !IsOpen(status);
}
