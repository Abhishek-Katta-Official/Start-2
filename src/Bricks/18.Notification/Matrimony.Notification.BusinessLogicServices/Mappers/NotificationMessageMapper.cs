using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.DTOs.Responses;
using Matrimony.Notification.Models.ValueObjects;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationMessageMapper
{
    public static NotificationMessageResponse MapToResponse(this NotificationMessage entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static NotificationMessageStatisticsResponse MapToResponse(this NotificationMessageStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
