namespace Matrimony.Notification.Domain.Rules;

public static class NotificationErrorCodes
{
    public const string NotFound = "notification.not_found";

    public const string InvalidCursor = "notification.invalid_cursor";

    public const string PreferenceLocked = "notification.preference_locked";

    public const string InvalidChannel = "notification.invalid_channel";

    public const string InvalidCategory = "notification.invalid_category";

    public const string InvalidTimeZone = "notification.invalid_time_zone";

    public const string InvalidQuietHours = "notification.invalid_quiet_hours";
}
