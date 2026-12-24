using System.Text.Json;
using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationRealtimeMapper
{
    public static bool IsShownInCentre(this NotificationOutboxMessage message) =>
        message.EventType == NotificationEventTypes.NotificationsRead
        || (message.EventType == NotificationEventTypes.NotificationCreated && message.ReadCreatedPayload().IsInApp);

    public static RealtimeMessage MapToHint(this NotificationOutboxMessage message, int unreadCount) =>
        message.EventType == NotificationEventTypes.NotificationsRead
            ? new(RealtimeTopics.NotificationUnreadChanged, JsonSerializer.Serialize(new NotificationUnreadHint(unreadCount), NotificationJson.Options), message.OccurredOn)
            : new(RealtimeTopics.NotificationCreated, JsonSerializer.Serialize(message.ReadCreatedPayload().MapToCreatedHint(unreadCount), NotificationJson.Options), message.OccurredOn);

    private static NotificationCreatedPayload ReadCreatedPayload(this NotificationOutboxMessage message) =>
        JsonSerializer.Deserialize<NotificationCreatedPayload>(message.PayloadJson, NotificationJson.Options) ?? throw new JsonException("The notification payload is empty.");

    private static NotificationCreatedHint MapToCreatedHint(this NotificationCreatedPayload payload, int unreadCount) =>
        new(payload.NotificationId, payload.TypeCode, payload.Category, unreadCount);
}
