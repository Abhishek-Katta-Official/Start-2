using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationEventTypeMapper
{
    public static string MapToIntegrationEventType(string eventType) =>
        eventType switch
        {
            NotificationEventTypes.NotificationCreated => NotificationIntegrationEventTypes.NotificationCreated,
            NotificationEventTypes.NotificationDeliveryFailed => NotificationIntegrationEventTypes.NotificationDeliveryFailed,
            NotificationEventTypes.NotificationsRead => NotificationIntegrationEventTypes.NotificationsRead,
            NotificationEventTypes.NotificationPreferencesChanged => NotificationIntegrationEventTypes.NotificationPreferencesChanged,
            _ => throw new InvalidOperationException($"No integration event is defined for {eventType}."),
        };
}
