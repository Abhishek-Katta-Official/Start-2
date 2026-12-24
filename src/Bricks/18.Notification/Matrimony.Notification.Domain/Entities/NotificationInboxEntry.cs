using Matrimony.Notification.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Domain.Entities;

public sealed class NotificationInboxEntry : AuditableEntity
{
    private NotificationInboxEntry()
    {
    }

    public Guid EventId { get; private set; }

    public string SourceModule { get; private set; } = string.Empty;

    public Guid SourceEventId { get; private set; }

    public Guid RecipientUserId { get; private set; }

    public string TypeCode { get; private set; } = string.Empty;

    public InboxProcessingStatus ProcessingStatus { get; private set; }

    public string? Outcome { get; private set; }

    public Guid? NotificationId { get; private set; }

    public Guid? MergedIntoNotificationId { get; private set; }

    public DateTimeOffset ReceivedOn { get; private set; }

    public int DuplicateCount { get; private set; }

    public DateTimeOffset? LastDuplicateOn { get; private set; }

    public static NotificationInboxEntry Processed(Guid eventId, NotificationRequest request, Guid notificationId, DateTimeOffset now) =>
        Receive(eventId, request, InboxProcessingStatus.Processed, null, notificationId, now);

    public static NotificationInboxEntry Merged(Guid eventId, NotificationRequest request, Guid mergedIntoNotificationId, DateTimeOffset now)
    {
        var entry = Receive(eventId, request, InboxProcessingStatus.Processed, null, null, now);
        entry.MergedIntoNotificationId = mergedIntoNotificationId;
        return entry;
    }

    public static NotificationInboxEntry Rejected(Guid eventId, NotificationRequest request, string outcome, DateTimeOffset now) =>
        Receive(eventId, request, InboxProcessingStatus.Rejected, outcome, null, now);

    public void RecordDuplicate(DateTimeOffset now) => (DuplicateCount, LastDuplicateOn) = (DuplicateCount + 1, now);

    private static NotificationInboxEntry Receive(Guid eventId, NotificationRequest request, InboxProcessingStatus status, string? outcome, Guid? notificationId, DateTimeOffset now) =>
        new()
        {
            EventId = eventId,
            SourceModule = request.SourceModule,
            SourceEventId = request.SourceEventId,
            RecipientUserId = request.RecipientUserId,
            TypeCode = request.TypeCode,
            ProcessingStatus = status,
            Outcome = outcome,
            NotificationId = notificationId,
            ReceivedOn = now,
        };
}
