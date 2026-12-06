using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class PrivacySafetyOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    public const int CurrentEventVersion = 1;

    private PrivacySafetyOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public int EventVersion { get; private set; }

    public Guid SubjectUserId { get; private set; }

    public Guid? RelatedUserId { get; private set; }

    public string? Code { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static PrivacySafetyOutboxMessage Create(string eventType, Guid subjectUserId, Guid? relatedUserId, string? code, DateTimeOffset now) =>
        new() { EventType = eventType, EventVersion = CurrentEventVersion, SubjectUserId = subjectUserId, RelatedUserId = relatedUserId, Code = code, OccurredOn = now };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
