using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Payment.Domain.Entities;
using PaymentOrder = Matrimony.Payment.Domain.Entities.PaymentOrder;
using PaymentRefund = Matrimony.Payment.Domain.Entities.PaymentRefund;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.SharedKernel.Payments;

namespace Matrimony.Payment.BusinessLogicServices.Helpers;

public sealed class PaymentOutcomeRecorder(IPaymentLedgerRepository ledger, TimeProvider timeProvider)
{
    public const string GatewayDeclined = "gateway_declined";

    public void Apply(PaymentOrder order, PaymentStatus status, string gatewayPaymentReference)
    {
        if (status == PaymentStatus.Captured && order.Capture(gatewayPaymentReference, timeProvider.GetUtcNow())) Record(order, PaymentTransactionStatus.Succeeded, PaymentEventTypes.PaymentSucceeded);
        else if (status == PaymentStatus.Failed && order.Fail(PaymentOrderStatus.Failed, GatewayDeclined, timeProvider.GetUtcNow())) Record(order, PaymentTransactionStatus.Failed, PaymentEventTypes.PaymentFailed);
    }

    public void Expire(PaymentOrder order)
    {
        if (order.Fail(PaymentOrderStatus.Expired, "checkout_expired", timeProvider.GetUtcNow())) Record(order, PaymentTransactionStatus.Failed, PaymentEventTypes.PaymentFailed);
    }

    public void Decline(PaymentOrder order, string failureCode)
    {
        if (order.Fail(PaymentOrderStatus.Failed, failureCode, timeProvider.GetUtcNow())) Record(order, PaymentTransactionStatus.Failed, PaymentEventTypes.PaymentFailed);
    }

    public void RecordRefund(PaymentOrder order, PaymentRefund refund)
    {
        ledger.AddTransaction(PaymentTransaction.RecordRefund(refund, timeProvider.GetUtcNow()));
        if (refund.Status == PaymentRefundStatus.Succeeded) ledger.AddOutbox(PaymentOutboxMessage.Create(PaymentEventTypes.RefundSucceeded, order, timeProvider.GetUtcNow()));
    }

    private void Record(PaymentOrder order, PaymentTransactionStatus status, string eventType)
    {
        ledger.AddTransaction(PaymentTransaction.Record(order, PaymentTransactionType.Sale, status, timeProvider.GetUtcNow()));
        ledger.AddOutbox(PaymentOutboxMessage.Create(eventType, order, timeProvider.GetUtcNow()));
    }
}
