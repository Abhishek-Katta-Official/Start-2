using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakePreferenceRepository : INotificationPreferenceRepository
{
    public List<NotificationPreference> Preferences { get; } = [];

    public List<NotificationRecipientSetting> Settings { get; } = [];

    public void Add(NotificationPreference preference) => Preferences.Add(preference);

    public void Add(NotificationRecipientSetting setting) => Settings.Add(setting);

    public Task<IReadOnlyList<NotificationPreference>> ListByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<NotificationPreference>>(Preferences.Where(preference => preference.UserId == userId).ToList());

    public Task<NotificationRecipientSetting?> FindSettingAsync(Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult(Settings.FirstOrDefault(setting => setting.UserId == userId));
}
