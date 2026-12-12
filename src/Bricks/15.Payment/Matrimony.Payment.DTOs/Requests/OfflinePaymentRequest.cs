namespace Matrimony.Payment.DTOs.Requests;

public sealed record OfflinePaymentRequest(string Method, string Reference, long AmountMinorUnits, DateTimeOffset ReceivedOn, string? Note);
