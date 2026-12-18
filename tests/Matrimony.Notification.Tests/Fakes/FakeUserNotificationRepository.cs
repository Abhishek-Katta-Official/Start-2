using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeUserNotificationRepository : IUserNotificationRepository
{
    public List<UserNotification> Notifications { get; } = [];

    public void Add(UserNotification notification) => Notifications.Add(notification);

    public Task<IReadOnlyDictionary<UserNotificationStatus, int>> CountByStatusAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<UserNotificationStatus, int>>(Notifications.GroupBy(item => item.Status).ToDictionary(group => group.Key, group => group.Count()));

    public Task<int> CountDismissedAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Notifications.Count(item => item.DismissedOn is not null));
}
