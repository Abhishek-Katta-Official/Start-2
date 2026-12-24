using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.DTOs.Responses;

namespace Matrimony.Notification.BusinessLogicServices.Interfaces;

public interface INotificationCentreService
{
    Task<NotificationPageResponse> ListMineAsync(Guid userId, NotificationListRequest request, CancellationToken cancellationToken);

    Task<NotificationUnreadCountResponse> CountUnreadAsync(Guid userId, CancellationToken cancellationToken);

    Task<NotificationItemResponse> FindMineAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken);

    Task<NotificationUnreadCountResponse> MarkReadAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken);

    Task<NotificationUnreadCountResponse> MarkAllReadAsync(Guid userId, MarkNotificationsReadRequest request, CancellationToken cancellationToken);

    Task<NotificationUnreadCountResponse> DismissAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken);
}
