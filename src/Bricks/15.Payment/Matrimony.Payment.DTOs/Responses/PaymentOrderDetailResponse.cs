namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentOrderDetailResponse(PaymentOrderResponse Order, IReadOnlyList<PaymentTransactionResponse> Transactions);
