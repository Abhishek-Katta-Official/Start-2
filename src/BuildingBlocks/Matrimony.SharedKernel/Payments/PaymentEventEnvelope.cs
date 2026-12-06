namespace Matrimony.SharedKernel.Payments;

public sealed record PaymentEventEnvelope(Guid EventId, string EventType, Guid PaymentOrderId, string Purpose, Guid BusinessReferenceId, Guid PayerUserId, long AmountMinorUnits, string Currency, DateTimeOffset OccurredOn);
