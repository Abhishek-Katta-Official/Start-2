namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public static class NotificationIntegrationEventTypes
{
    public const string SourceModule = "notification";

    public const int SchemaVersion = 1;

    public const string NotificationRequested = "notification.requested.v1";

    public const string NotificationCreated = "notification.created.v1";

    public const string NotificationDeliveryFailed = "notification.delivery_failed.v1";

    public const string NotificationsRead = "notification.read.v1";

    public const string NotificationPreferencesChanged = "notification.preferences_changed.v1";
}
