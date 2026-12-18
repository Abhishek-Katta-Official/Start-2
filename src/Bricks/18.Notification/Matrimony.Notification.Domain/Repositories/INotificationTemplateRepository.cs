using Matrimony.Notification.Domain.Entities;

namespace Matrimony.Notification.Domain.Repositories;

public interface INotificationTemplateRepository
{
    Task<IReadOnlyList<NotificationTemplate>> ListPublishedAsync(string templateCode, CancellationToken cancellationToken);
}
