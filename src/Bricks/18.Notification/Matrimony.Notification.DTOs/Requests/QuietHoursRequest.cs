namespace Matrimony.Notification.DTOs.Requests;

public sealed record QuietHoursRequest(bool IsEnabled, string? Start, string? End, string? TimeZoneId);
