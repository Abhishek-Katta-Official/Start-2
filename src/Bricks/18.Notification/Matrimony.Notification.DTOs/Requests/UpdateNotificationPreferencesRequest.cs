namespace Matrimony.Notification.DTOs.Requests;

public sealed record UpdateNotificationPreferencesRequest(int? ExpectedVersion, IReadOnlyList<NotificationPreferenceChange>? Preferences, QuietHoursRequest? QuietHours = null);
