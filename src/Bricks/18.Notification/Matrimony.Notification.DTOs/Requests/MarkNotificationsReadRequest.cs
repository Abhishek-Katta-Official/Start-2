namespace Matrimony.Notification.DTOs.Requests;

public sealed record MarkNotificationsReadRequest(DateTimeOffset? UpTo = null, string? Category = null);
