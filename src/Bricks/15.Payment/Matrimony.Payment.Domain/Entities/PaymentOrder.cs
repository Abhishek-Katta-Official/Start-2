using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Payment.Domain.Entities;

public sealed class PaymentOrder : AuditableEntity, IPaymentPlaced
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

    public Guid? TenantId { get; private set; }

    public Guid? BranchId { get; private set; }

    public long RefundReservedMinorUnits { get; private set; }

    public long RefundedMinorUnits { get; private set; }

    public long RefundableMinorUnits => PaymentSettlementRules.IsRefundable(Status) ? AmountMinorUnits - RefundedMinorUnits - RefundReservedMinorUnits : 0;

    public bool IsOffline => Gateway == PaymentSettlementRules.OfflineGateway;

    public static PaymentOrder Open(PaymentOrderOpening opening, DateTimeOffset now)
    {
        PaymentOrderRules.EnsureValid(opening);
        return new PaymentOrder
        {
            OrderNumber = opening.OrderNumber, Purpose = opening.Purpose.Trim().ToUpperInvariant(), BusinessReferenceId = opening.BusinessReferenceId, PayerUserId = opening.PayerUserId,
            AmountMinorUnits = opening.AmountMinorUnits, Currency = opening.Currency.Trim().ToUpperInvariant(), Status = PaymentOrderStatus.Created,
            IdempotencyKey = opening.IdempotencyKey, ExpiresOn = now.Add(PaymentOrderRules.CheckoutLifetime), TenantId = opening.TenantId, BranchId = opening.BranchId,
        };
    }

    public bool Matches(long amountMinorUnits, string currency) => amountMinorUnits == AmountMinorUnits && string.Equals(currency, Currency, StringComparison.OrdinalIgnoreCase);

    public void AttachGateway(string gateway, string gatewayOrderReference)
    {
        EnsureOpen(PaymentOrderStatus.Pending);
        (Gateway, GatewayOrderReference, Status) = (gateway, gatewayOrderReference, PaymentOrderStatus.Pending);
    }

    public void AwaitOfflinePayment(DateTimeOffset now)
    {
        EnsureOpen(PaymentOrderStatus.Pending);
        (Gateway, GatewayOrderReference, Status, ExpiresOn) = (PaymentSettlementRules.OfflineGateway, OrderNumber, PaymentOrderStatus.Pending, now.Add(PaymentSettlementRules.OfflineConfirmationWindow));
    }

    public void ReserveRefund(long amountMinorUnits)
    {
        if (!PaymentSettlementRules.IsRefundable(Status)) throw PaymentErrors.InvalidTransition(Status.ToString(), PaymentOrderStatus.Refunded.ToString());
        if (amountMinorUnits > RefundableMinorUnits) throw PaymentErrors.RefundExceedsBalance(RefundableMinorUnits);
        RefundReservedMinorUnits += amountMinorUnits;
    }

    public void ReleaseRefund(long amountMinorUnits) => RefundReservedMinorUnits = Math.Max(0, RefundReservedMinorUnits - amountMinorUnits);

    public void CompleteRefund(long amountMinorUnits)
    {
        ReleaseRefund(amountMinorUnits);
        RefundedMinorUnits += amountMinorUnits;
        Status = RefundedMinorUnits >= AmountMinorUnits ? PaymentOrderStatus.Refunded : PaymentOrderStatus.PartiallyRefunded;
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
