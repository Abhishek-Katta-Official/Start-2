namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentWebhookReceiptResponse(Guid Id, string Gateway, string Reference, bool IsSignatureValid, string ProcessingStatus, string? FailureCode, Guid? PaymentOrderId, DateTimeOffset ReceivedOn);
