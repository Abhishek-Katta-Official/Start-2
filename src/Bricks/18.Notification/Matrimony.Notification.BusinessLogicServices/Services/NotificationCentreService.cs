using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.DTOs.Responses;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationCentreService(IUserNotificationRepository notifications, NotificationReadMarker marker) : INotificationCentreService
{
    public const int DefaultLimit = 20;

    public const int MaximumLimit = 50;

    public async Task<NotificationPageResponse> ListMineAsync(Guid userId, NotificationListRequest request, CancellationToken cancellationToken)
    {
        var limit = Math.Clamp(request.Limit ?? DefaultLimit, 1, MaximumLimit);
        var items = await notifications.ListForRecipientAsync(userId, ParseFilter(request.Category), NotificationCursor.Parse(request.Before), limit + 1, cancellationToken);
        return items.MapToPage(limit, await notifications.CountUnreadAsync(userId, cancellationToken));
    }

    public async Task<NotificationUnreadCountResponse> CountUnreadAsync(Guid userId, CancellationToken cancellationToken) =>
        new(await notifications.CountUnreadAsync(userId, cancellationToken));

    public async Task<NotificationItemResponse> FindMineAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken) =>
        (await notifications.RequireForRecipientAsync(userId, notificationId, cancellationToken)).MapToResponse();

    public async Task<NotificationUnreadCountResponse> MarkReadAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken)
    {
        await marker.MarkReadAsync(userId, notificationId, cancellationToken);
        return await CountUnreadAsync(userId, cancellationToken);
    }

    public async Task<NotificationUnreadCountResponse> MarkAllReadAsync(Guid userId, MarkNotificationsReadRequest request, CancellationToken cancellationToken)
    {
        await marker.MarkAllReadAsync(userId, ParseFilter(request.Category), request.UpTo, cancellationToken);
        return await CountUnreadAsync(userId, cancellationToken);
    }

    public async Task<NotificationUnreadCountResponse> DismissAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken)
    {
        await marker.DismissAsync(userId, notificationId, cancellationToken);
        return await CountUnreadAsync(userId, cancellationToken);
    }

    private static NotificationCategory? ParseFilter(string? category) =>
        string.IsNullOrWhiteSpace(category) ? null : NotificationTextParser.ParseCategory(category);
}
