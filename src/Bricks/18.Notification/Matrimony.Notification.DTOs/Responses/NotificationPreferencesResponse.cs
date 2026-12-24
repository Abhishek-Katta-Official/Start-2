namespace Matrimony.Notification.DTOs.Responses;

public sealed record NotificationPreferencesResponse(int Version, IReadOnlyList<string> Channels, IReadOnlyList<NotificationPreferenceResponse> Preferences, QuietHoursResponse QuietHours, QuietHoursResponse DefaultQuietHours);
