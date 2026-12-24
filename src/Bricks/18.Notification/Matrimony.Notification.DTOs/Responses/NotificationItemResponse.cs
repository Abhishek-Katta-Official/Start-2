namespace Matrimony.Notification.DTOs.Responses;

public sealed record NotificationItemResponse(
    Guid Id,
    string NotificationNumber,
    string TypeCode,
    string Category,
    string Title,
    string Body,
    string? DeepLink,
    int GroupCount,
    DateTimeOffset OccurredOn,
    bool IsRead,
    DateTimeOffset? ReadOn);
