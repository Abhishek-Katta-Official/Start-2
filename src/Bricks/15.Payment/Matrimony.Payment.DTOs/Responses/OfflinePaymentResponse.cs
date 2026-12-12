namespace Matrimony.Payment.DTOs.Responses;

public sealed record OfflinePaymentResponse(
    Guid Id, Guid PaymentOrderId, string Method, string Reference, long AmountMinorUnits, string Currency, DateTimeOffset ReceivedOn, string? Note, string Status,
    Guid RecordedByUserId, DateTimeOffset RecordedOn, Guid? DecidedByUserId, DateTimeOffset? DecidedOn, string? DecisionNote);
