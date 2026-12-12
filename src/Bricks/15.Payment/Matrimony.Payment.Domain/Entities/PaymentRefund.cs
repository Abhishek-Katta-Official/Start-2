using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Payment.Domain.Entities;

public sealed class PaymentRefund : AuditableEntity, IPaymentPlaced
{
    private PaymentRefund()
    {
    }

    public Guid PaymentOrderId { get; private set; }

    public string RefundNumber { get; private set; } = string.Empty;

    public long AmountMinorUnits { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public string Reason { get; private set; } = string.Empty;

    public PaymentRefundStatus Status { get; private set; }

    public Guid RequestedByUserId { get; private set; }

    public DateTimeOffset RequestedOn { get; private set; }

    public Guid? DecidedByUserId { get; private set; }

    public DateTimeOffset? DecidedOn { get; private set; }

    public string? DecisionNote { get; private set; }

    public string? GatewayRefundReference { get; private set; }

    public string? FailureCode { get; private set; }

    public DateTimeOffset? CompletedOn { get; private set; }

    public Guid? TenantId { get; private set; }

    public Guid? BranchId { get; private set; }

    public static PaymentRefund Request(PaymentOrder order, RefundOpening opening, DateTimeOffset now)
    {
        PaymentSettlementRules.EnsureValid(opening);
        order.ReserveRefund(opening.AmountMinorUnits);
        return new PaymentRefund
        {
            PaymentOrderId = order.Id, RefundNumber = opening.RefundNumber, AmountMinorUnits = opening.AmountMinorUnits, Currency = order.Currency, Reason = opening.Reason.Trim(),
            Status = PaymentRefundStatus.Requested, RequestedByUserId = opening.RequestedByUserId, RequestedOn = now, TenantId = order.TenantId, BranchId = order.BranchId,
        };
    }

    public void Approve(Guid decidedByUserId, string? note, DateTimeOffset now)
    {
        EnsureStatus(PaymentRefundStatus.Requested, PaymentRefundStatus.Approved);
        PaymentSettlementRules.EnsureDifferentPerson(RequestedByUserId, decidedByUserId);
        (Status, DecidedByUserId, DecisionNote, DecidedOn) = (PaymentRefundStatus.Approved, decidedByUserId, note?.Trim(), now);
    }

    public void Cancel(PaymentOrder order, Guid decidedByUserId, string? note, DateTimeOffset now)
    {
        EnsureStatus(PaymentRefundStatus.Requested, PaymentRefundStatus.Cancelled);
        order.ReleaseRefund(AmountMinorUnits);
        (Status, DecidedByUserId, DecisionNote, DecidedOn) = (PaymentRefundStatus.Cancelled, decidedByUserId, note?.Trim(), now);
    }

    public void Submit() => Status = NextFrom(PaymentRefundStatus.Approved, PaymentRefundStatus.Submitted);

    public void Succeed(PaymentOrder order, string gatewayRefundReference, DateTimeOffset now)
    {
        EnsureStatus(PaymentRefundStatus.Submitted, PaymentRefundStatus.Succeeded);
        order.CompleteRefund(AmountMinorUnits);
        (Status, GatewayRefundReference, CompletedOn) = (PaymentRefundStatus.Succeeded, gatewayRefundReference, now);
    }

    public void Fail(PaymentOrder order, string failureCode, DateTimeOffset now)
    {
        EnsureStatus(PaymentRefundStatus.Submitted, PaymentRefundStatus.Failed);
        order.ReleaseRefund(AmountMinorUnits);
        (Status, FailureCode, CompletedOn) = (PaymentRefundStatus.Failed, failureCode, now);
    }

    private PaymentRefundStatus NextFrom(PaymentRefundStatus expected, PaymentRefundStatus next)
    {
        EnsureStatus(expected, next);
        return next;
    }

    private void EnsureStatus(PaymentRefundStatus expected, PaymentRefundStatus next)
    {
        if (Status != expected) throw PaymentErrors.InvalidTransition(Status.ToString(), next.ToString());
    }
}
