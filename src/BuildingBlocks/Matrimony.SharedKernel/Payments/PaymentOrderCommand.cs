namespace Matrimony.SharedKernel.Payments;

public sealed record PaymentOrderCommand(string Purpose, Guid BusinessReferenceId, Guid PayerUserId, long AmountMinorUnits, string Currency, string IdempotencyKey);
