using Matrimony.SharedKernel;

namespace Matrimony.Subscription.Domain.Entities;

public sealed class SubscriptionOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private SubscriptionOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid SubscriptionId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public string PlanCode { get; private set; } = string.Empty;

    public string Status { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static SubscriptionOutboxMessage Create(string eventType, PlanSubscription subscription, DateTimeOffset now) =>
        new() { EventType = eventType, SubscriptionId = subscription.Id, OwnerUserId = subscription.OwnerUserId, PlanCode = subscription.PlanCode, Status = subscription.Status.ToString(), OccurredOn = now };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
