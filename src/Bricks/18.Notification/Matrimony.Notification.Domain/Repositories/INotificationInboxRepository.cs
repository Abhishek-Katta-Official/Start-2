using Matrimony.Notification.Domain.Entities;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Domain.Repositories;

public interface INotificationInboxRepository
{
    void Add(NotificationInboxEntry entry);

    Task<NotificationInboxEntry?> FindAsync(NotificationRequest request, CancellationToken cancellationToken);
}
