using Matrimony.Notification.DTOs.Responses;

namespace Matrimony.Notification.BusinessLogicServices.Interfaces;

public interface INotificationMessageService
{
    Task<NotificationMessageResponse> CreateAsync(CancellationToken cancellationToken);

    Task<NotificationMessageResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationMessageResponse>> ListAsync(CancellationToken cancellationToken);

    Task<NotificationMessageStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
