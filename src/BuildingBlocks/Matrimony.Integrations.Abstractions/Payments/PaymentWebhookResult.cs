namespace Matrimony.Integrations.Abstractions.Payments;

public sealed record PaymentWebhookResult(bool IsSignatureValid, string GatewayOrderId, string GatewayPaymentId, PaymentStatus Status, long? AmountInPaise = null, string? Currency = null);
