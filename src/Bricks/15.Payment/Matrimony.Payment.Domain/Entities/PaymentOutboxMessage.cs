using Matrimony.SharedKernel;

namespace Matrimony.Payment.Domain.Entities;

public sealed class PaymentOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private PaymentOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid PaymentOrderId { get; private set; }

    public string Purpose { get; private set; } = string.Empty;

    public Guid BusinessReferenceId { get; private set; }

    public Guid PayerUserId { get; private set; }

    public long AmountMinorUnits { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static PaymentOutboxMessage Create(string eventType, PaymentOrder order, DateTimeOffset now) =>
        new()
        {
            EventType = eventType, PaymentOrderId = order.Id, Purpose = order.Purpose, BusinessReferenceId = order.BusinessReferenceId, PayerUserId = order.PayerUserId,
            AmountMinorUnits = order.AmountMinorUnits, Currency = order.Currency, OccurredOn = now,
        };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
