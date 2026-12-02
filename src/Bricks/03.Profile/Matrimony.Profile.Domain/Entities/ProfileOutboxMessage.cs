using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class ProfileOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private ProfileOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid ProfileId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static ProfileOutboxMessage Create(string eventType, MemberProfile profile, string payload, DateTimeOffset occurredOn) =>
        new() { EventType = eventType, ProfileId = profile.Id, OwnerUserId = profile.OwnerUserId, Payload = payload, OccurredOn = occurredOn };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
