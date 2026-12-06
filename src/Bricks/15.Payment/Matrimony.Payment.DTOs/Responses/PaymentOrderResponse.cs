namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentOrderResponse(Guid Id, string OrderNumber, string Purpose, Guid BusinessReferenceId, long AmountMinorUnits, string Currency, string Status, string? Gateway, DateTimeOffset CreatedOn, DateTimeOffset ExpiresOn, DateTimeOffset? CapturedOn, string? FailureCode);
