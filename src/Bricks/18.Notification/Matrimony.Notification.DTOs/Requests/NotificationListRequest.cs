namespace Matrimony.Notification.DTOs.Requests;

public sealed record NotificationListRequest(string? Category = null, string? Before = null, int? Limit = null);
