namespace Matrimony.Notification.DTOs.Responses;

public sealed record NotificationPageResponse(IReadOnlyList<NotificationItemResponse> Items, string? NextCursor, int UnreadCount);
