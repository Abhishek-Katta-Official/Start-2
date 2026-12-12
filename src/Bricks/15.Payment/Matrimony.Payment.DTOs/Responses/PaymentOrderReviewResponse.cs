namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentOrderReviewResponse(
    PaymentOrderResponse Order, IReadOnlyList<PaymentTransactionResponse> Transactions, IReadOnlyList<PaymentWebhookReceiptResponse> Receipts,
    IReadOnlyList<PaymentRefundResponse> Refunds, IReadOnlyList<OfflinePaymentResponse> OfflinePayments);
