namespace Matrimony.Notification.DTOs.Responses;

public sealed record QuietHoursResponse(bool IsEnabled, string Start, string End, string TimeZoneId);
