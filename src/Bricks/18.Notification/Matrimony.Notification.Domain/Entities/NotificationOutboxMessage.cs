using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Entities;

public sealed class NotificationOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    public const int MaximumErrorLength = 500;

    private NotificationOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid? NotificationId { get; private set; }

    public Guid RecipientUserId { get; private set; }

    public string PayloadJson { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static NotificationOutboxMessage Create(string eventType, UserNotification notification, string payloadJson, DateTimeOffset now) =>
        new()
        {
            EventType = eventType,
            NotificationId = notification.Id,
            RecipientUserId = notification.RecipientUserId,
            PayloadJson = payloadJson,
            OccurredOn = now,
        };

    public static NotificationOutboxMessage CreateForUser(string eventType, Guid userId, string payloadJson, DateTimeOffset now) =>
        new()
        {
            EventType = eventType,
            RecipientUserId = userId,
            PayloadJson = payloadJson,
            OccurredOn = now,
        };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > MaximumErrorLength ? error[..MaximumErrorLength] : error);
}
