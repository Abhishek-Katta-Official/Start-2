using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PreferenceOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private PreferenceOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid PreferenceSetId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static PreferenceOutboxMessage Create(string eventType, Guid preferenceSetId, Guid ownerUserId, string payload, DateTimeOffset occurredOn) =>
        new() { EventType = eventType, PreferenceSetId = preferenceSetId, OwnerUserId = ownerUserId, Payload = payload, OccurredOn = occurredOn };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
