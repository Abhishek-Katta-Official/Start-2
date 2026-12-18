using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class UserNotificationRepository(NotificationDbContext context) : IUserNotificationRepository
{
    public void Add(UserNotification notification) => context.UserNotifications.Add(notification);

    public async Task<IReadOnlyDictionary<UserNotificationStatus, int>> CountByStatusAsync(CancellationToken cancellationToken) =>
        await context.UserNotifications
            .GroupBy(notification => notification.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.Status, group => group.Count, cancellationToken);

    public Task<int> CountDismissedAsync(CancellationToken cancellationToken) =>
        context.UserNotifications.CountAsync(notification => notification.DismissedOn != null, cancellationToken);
}
