using Matrimony.Notification.Domain.Entities;

namespace Matrimony.Notification.Domain.Repositories;

public interface INotificationPreferenceRepository
{
    void Add(NotificationPreference preference);

    void Add(NotificationRecipientSetting setting);

    Task<IReadOnlyList<NotificationPreference>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<NotificationRecipientSetting?> FindSettingAsync(Guid userId, CancellationToken cancellationToken);
}
