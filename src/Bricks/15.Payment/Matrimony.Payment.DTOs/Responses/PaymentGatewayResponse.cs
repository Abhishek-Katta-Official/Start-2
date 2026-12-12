namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentGatewayResponse(string Name, bool IsSimulated, string WebhookPath);
