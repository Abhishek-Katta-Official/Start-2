namespace Matrimony.Payment.Domain.Values;

public sealed record PaymentOrderOpening(string OrderNumber, string Purpose, Guid BusinessReferenceId, Guid PayerUserId, long AmountMinorUnits, string Currency, string IdempotencyKey);
