using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.DTOs.Responses;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationStatisticsService(IUserNotificationRepository notifications) : INotificationStatisticsService
{
    public async Task<NotificationStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var counts = await notifications.CountByStatusAsync(cancellationToken);
        var dismissed = await notifications.CountDismissedAsync(cancellationToken);
        return counts.MapToStatistics(dismissed).MapToResponse();
    }
}
