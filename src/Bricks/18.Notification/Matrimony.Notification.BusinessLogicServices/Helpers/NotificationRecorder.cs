using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationRecorder(IntakeContextReader contexts, NotificationBuilder builder, IUserNotificationRepository notifications, INotificationOutboxRepository outbox, TimeProvider timeProvider)
{
    public async Task<NotificationInboxEntry> RecordAsync(Guid eventId, NotificationRequest request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        try
        {
            var notification = await AddNotificationAsync(request, now, cancellationToken);
            return NotificationInboxEntry.Processed(eventId, request, notification.Id, now);
        }
        catch (BusinessRuleException exception) when (NotificationOutcomeCodes.IsRejection(exception.Code))
        {
            return NotificationInboxEntry.Rejected(eventId, request, exception.Code, now);
        }
    }

    private async Task<UserNotification> AddNotificationAsync(NotificationRequest request, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var notification = await builder.BuildAsync(await contexts.ReadAsync(request, now, cancellationToken), cancellationToken);
        notifications.Add(notification);
        outbox.Add(NotificationOutboxMessage.Create(NotificationEventTypes.NotificationCreated, notification, notification.MapToCreatedPayload(), now));
        return notification;
    }
}
