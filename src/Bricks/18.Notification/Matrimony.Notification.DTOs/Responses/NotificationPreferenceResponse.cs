namespace Matrimony.Notification.DTOs.Responses;

public sealed record NotificationPreferenceResponse(string Category, string Channel, bool IsEnabled, bool IsLocked, bool IsOnByDefault, bool NeedsConsent);
