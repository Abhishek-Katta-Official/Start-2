using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationReadMarker(IUserNotificationRepository notifications, INotificationOutboxRepository outbox, INotificationUnitOfWork unitOfWork, NotificationWorkScheduler workScheduler, TimeProvider timeProvider) : INotificationReadMarker
{
    public const int BatchSize = 200;

    public Task<int> MarkReadAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(async () => await SaveAsync(userId, [await notifications.RequireForRecipientAsync(userId, notificationId, cancellationToken)], (item, now) => item.MarkRead(now), cancellationToken));

    public Task<int> DismissAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(async () => await SaveAsync(userId, [await notifications.RequireForRecipientAsync(userId, notificationId, cancellationToken)], (item, now) => item.Dismiss(now), cancellationToken));

    public async Task MarkAllReadAsync(Guid userId, NotificationCategory? category, DateTimeOffset? upTo, CancellationToken cancellationToken)
    {
        var limit = LimitToNow(upTo);
        while (await MarkBatchReadAsync(userId, category, limit, cancellationToken) == BatchSize) cancellationToken.ThrowIfCancellationRequested();
    }

    public Task MarkGroupReadAsync(Guid recipientUserId, string typeCode, string groupKey, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(async () => await notifications.FindOpenGroupAsync(recipientUserId, typeCode, groupKey, cancellationToken) is { } open
            ? await SaveAsync(recipientUserId, [open], (item, now) => item.MarkRead(now), cancellationToken)
            : 0);

    private Task<int> MarkBatchReadAsync(Guid userId, NotificationCategory? category, DateTimeOffset limit, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(async () => await SaveAsync(userId, await notifications.ListUnreadAsync(userId, category, limit, BatchSize, cancellationToken), (item, now) => item.MarkRead(now), cancellationToken));

    private async Task<int> SaveAsync(Guid userId, IReadOnlyList<UserNotification> items, Func<UserNotification, DateTimeOffset, bool> change, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var changedCount = items.Count(item => change(item, now));
        if (changedCount > 0) await CommitAsync(NotificationOutboxMessage.CreateForUser(NotificationEventTypes.NotificationsRead, userId, NotificationOutboxMapper.MapToReadPayload(userId, changedCount), now), cancellationToken);
        return changedCount;
    }

    private async Task CommitAsync(NotificationOutboxMessage message, CancellationToken cancellationToken)
    {
        outbox.Add(message);
        await workScheduler.ScheduleAfterCommitAsync(await unitOfWork.SaveChangesAsync(cancellationToken), cancellationToken);
    }

    private DateTimeOffset LimitToNow(DateTimeOffset? upTo)
    {
        var now = timeProvider.GetUtcNow();
        return upTo is { } limit && limit < now ? limit : now;
    }
}
