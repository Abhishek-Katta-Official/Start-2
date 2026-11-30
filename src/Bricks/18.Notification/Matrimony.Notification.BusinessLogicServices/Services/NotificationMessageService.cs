using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.DTOs.Responses;
using Matrimony.Notification.Models.ValueObjects;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationMessageService(INotificationMessageRepository repository) : INotificationMessageService
{
    public async Task<NotificationMessageResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = NotificationMessage.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<NotificationMessageResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<NotificationMessageResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<NotificationMessageStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new NotificationMessageStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == NotificationMessageStatus.Active),
            entities.Count(entity => entity.Status == NotificationMessageStatus.Archived));
        return statistics.MapToResponse();
    }
}
