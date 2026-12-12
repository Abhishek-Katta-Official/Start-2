using Matrimony.Payment.Domain.Entities;

namespace Matrimony.Payment.BusinessLogicServices.Values;

public sealed record PaymentOrderLedger(
    PaymentOrder Order, IReadOnlyList<PaymentTransaction> Transactions, IReadOnlyList<PaymentWebhookReceipt> Receipts, IReadOnlyList<PaymentRefund> Refunds, IReadOnlyList<OfflinePayment> OfflinePayments);
