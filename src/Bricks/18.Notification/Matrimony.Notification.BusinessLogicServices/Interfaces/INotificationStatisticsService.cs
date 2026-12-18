using Matrimony.Notification.DTOs.Responses;

namespace Matrimony.Notification.BusinessLogicServices.Interfaces;

public interface INotificationStatisticsService
{
    Task<NotificationStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
