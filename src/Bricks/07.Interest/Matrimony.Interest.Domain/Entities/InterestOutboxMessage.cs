using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private InterestOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid? InterestRequestId { get; private set; }

    public Guid? ConnectionId { get; private set; }

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static InterestOutboxMessage Create(string eventType, Guid? interestRequestId, Guid? connectionId, string payload, DateTimeOffset occurredOn) =>
        new() { EventType = eventType, InterestRequestId = interestRequestId, ConnectionId = connectionId, Payload = payload, OccurredOn = occurredOn };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
