using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.DTOs.Responses;

namespace Matrimony.Notification.BusinessLogicServices.Interfaces;

public interface INotificationPreferenceService
{
    Task<NotificationPreferencesResponse> ReadMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<NotificationPreferencesResponse> UpdateMineAsync(Guid userId, UpdateNotificationPreferencesRequest request, CancellationToken cancellationToken);
}
