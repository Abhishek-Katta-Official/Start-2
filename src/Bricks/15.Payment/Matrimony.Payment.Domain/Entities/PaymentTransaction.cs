using Matrimony.Payment.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Payment.Domain.Entities;

public sealed class PaymentTransaction : AuditableEntity
{
    private PaymentTransaction()
    {
    }

    public Guid PaymentOrderId { get; private set; }

    public PaymentTransactionType TransactionType { get; private set; }

    public PaymentTransactionStatus Status { get; private set; }

    public string? GatewayReference { get; private set; }

    public long AmountMinorUnits { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public string? FailureCode { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public static PaymentTransaction Record(PaymentOrder order, PaymentTransactionType type, PaymentTransactionStatus status, DateTimeOffset now) =>
        new()
        {
            PaymentOrderId = order.Id, TransactionType = type, Status = status, GatewayReference = order.GatewayPaymentReference, AmountMinorUnits = order.AmountMinorUnits,
            Currency = order.Currency, FailureCode = order.FailureCode, OccurredOn = now,
        };

    public static PaymentTransaction RecordRefund(PaymentRefund refund, DateTimeOffset now) =>
        new()
        {
            PaymentOrderId = refund.PaymentOrderId, TransactionType = PaymentTransactionType.Refund, Status = refund.Status == PaymentRefundStatus.Succeeded ? PaymentTransactionStatus.Succeeded : PaymentTransactionStatus.Failed,
            GatewayReference = refund.GatewayRefundReference, AmountMinorUnits = refund.AmountMinorUnits, Currency = refund.Currency, FailureCode = refund.FailureCode, OccurredOn = now,
        };
}
