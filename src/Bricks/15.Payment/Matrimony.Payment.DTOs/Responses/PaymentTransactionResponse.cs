namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentTransactionResponse(Guid Id, string TransactionType, string Status, string? GatewayReference, long AmountMinorUnits, string Currency, string? FailureCode, DateTimeOffset OccurredOn);
