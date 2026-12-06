using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Payment.Domain.Entities;

public sealed class PaymentOrder : AuditableEntity
{
    private PaymentOrder()
    {
    }

    public string OrderNumber { get; private set; } = string.Empty;

    public string Purpose { get; private set; } = string.Empty;

    public Guid BusinessReferenceId { get; private set; }

    public Guid PayerUserId { get; private set; }

    public long AmountMinorUnits { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public PaymentOrderStatus Status { get; private set; }

    public string IdempotencyKey { get; private set; } = string.Empty;

    public string? Gateway { get; private set; }

    public string? GatewayOrderReference { get; private set; }

    public string? GatewayPaymentReference { get; private set; }

    public DateTimeOffset ExpiresOn { get; private set; }

    public DateTimeOffset? CapturedOn { get; private set; }

    public DateTimeOffset? FailedOn { get; private set; }

    public string? FailureCode { get; private set; }

    public static PaymentOrder Open(PaymentOrderOpening opening, DateTimeOffset now)
    {
        PaymentOrderRules.EnsureValid(opening);
        return new PaymentOrder
        {
            OrderNumber = opening.OrderNumber, Purpose = opening.Purpose.Trim().ToUpperInvariant(), BusinessReferenceId = opening.BusinessReferenceId, PayerUserId = opening.PayerUserId,
            AmountMinorUnits = opening.AmountMinorUnits, Currency = opening.Currency.Trim().ToUpperInvariant(), Status = PaymentOrderStatus.Created,
            IdempotencyKey = opening.IdempotencyKey, ExpiresOn = now.Add(PaymentOrderRules.CheckoutLifetime),
        };
    }

    public bool Matches(long amountMinorUnits, string currency) => amountMinorUnits == AmountMinorUnits && string.Equals(currency, Currency, StringComparison.OrdinalIgnoreCase);

    public void AttachGateway(string gateway, string gatewayOrderReference)
    {
        EnsureOpen(PaymentOrderStatus.Pending);
        (Gateway, GatewayOrderReference, Status) = (gateway, gatewayOrderReference, PaymentOrderStatus.Pending);
    }

    public bool Capture(string gatewayPaymentReference, DateTimeOffset now)
    {
        if (Status == PaymentOrderStatus.Captured) return false;
        EnsureOpen(PaymentOrderStatus.Captured);
        (Status, GatewayPaymentReference, CapturedOn) = (PaymentOrderStatus.Captured, gatewayPaymentReference, now);
        return true;
    }

    public bool Fail(PaymentOrderStatus finalStatus, string failureCode, DateTimeOffset now)
    {
        if (!PaymentOrderRules.IsOpen(Status)) return false;
        (Status, FailureCode, FailedOn) = (finalStatus, failureCode, now);
        return true;
    }

    private void EnsureOpen(PaymentOrderStatus next)
    {
        if (!PaymentOrderRules.IsOpen(Status)) throw PaymentErrors.InvalidTransition(Status.ToString(), next.ToString());
    }
}
