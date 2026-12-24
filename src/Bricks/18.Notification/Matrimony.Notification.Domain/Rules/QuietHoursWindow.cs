namespace Matrimony.Notification.Domain.Rules;

public sealed record QuietHoursWindow(bool IsEnabled, TimeOnly Start, TimeOnly End, string TimeZoneId);
