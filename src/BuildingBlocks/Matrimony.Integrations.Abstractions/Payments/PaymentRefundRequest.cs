namespace Matrimony.Integrations.Abstractions.Payments;

public sealed record PaymentRefundRequest(string GatewayPaymentId, long AmountInPaise, string Reason);
