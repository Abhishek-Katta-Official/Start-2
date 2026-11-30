namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentTransactionResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
