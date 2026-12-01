namespace Matrimony.Integrations.Abstractions.Payments;

public sealed record PaymentWebhook(string Payload, string Signature);
