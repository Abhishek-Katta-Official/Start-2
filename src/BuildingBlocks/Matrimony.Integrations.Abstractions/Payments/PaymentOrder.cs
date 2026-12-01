namespace Matrimony.Integrations.Abstractions.Payments;

public sealed record PaymentOrder(string Gateway, string GatewayOrderId, Uri? CheckoutUrl, PaymentStatus Status);
