using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class NotificationPreferenceRepository(NotificationDbContext context) : INotificationPreferenceRepository
{
    public void Add(NotificationPreference preference) => context.NotificationPreferences.Add(preference);

    public void Add(NotificationRecipientSetting setting) => context.NotificationRecipientSettings.Add(setting);

    public async Task<IReadOnlyList<NotificationPreference>> ListByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.NotificationPreferences.Where(preference => preference.UserId == userId).ToListAsync(cancellationToken);

    public Task<NotificationRecipientSetting?> FindSettingAsync(Guid userId, CancellationToken cancellationToken) =>
        context.NotificationRecipientSettings.FirstOrDefaultAsync(setting => setting.UserId == userId, cancellationToken);
}
