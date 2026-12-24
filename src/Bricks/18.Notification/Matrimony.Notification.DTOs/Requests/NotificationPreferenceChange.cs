namespace Matrimony.Notification.DTOs.Requests;

public sealed record NotificationPreferenceChange(string Category, string Channel, bool IsEnabled);
