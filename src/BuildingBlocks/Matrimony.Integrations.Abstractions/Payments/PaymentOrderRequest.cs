namespace Matrimony.Integrations.Abstractions.Payments;

public sealed record PaymentOrderRequest(string Reference, long AmountInPaise, string Currency, string CustomerPhone);
