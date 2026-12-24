using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Responses;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationItemMapper
{
    public static NotificationItemResponse MapToResponse(this UserNotification notification) =>
        new(
            notification.Id,
            notification.NotificationNumber,
            notification.TypeCode,
            notification.Category.ToString(),
            notification.Title,
            notification.Body,
            notification.DeepLink,
            notification.GroupCount,
            notification.LastOccurredOn,
            notification.ReadOn is not null,
            notification.ReadOn);

    public static NotificationPageResponse MapToPage(this IReadOnlyList<UserNotification> notifications, int limit, int unreadCount) =>
        new(
            notifications.Take(limit).Select(MapToResponse).ToList(),
            notifications.Count > limit ? NotificationCursor.After(notifications[limit - 1]).Format() : null,
            unreadCount);
}
