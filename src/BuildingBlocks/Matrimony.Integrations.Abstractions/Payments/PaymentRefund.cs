namespace Matrimony.Integrations.Abstractions.Payments;

public sealed record PaymentRefund(string GatewayRefundId, PaymentStatus Status);
