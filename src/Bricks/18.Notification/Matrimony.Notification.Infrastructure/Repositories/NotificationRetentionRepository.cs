using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class NotificationRetentionRepository(NotificationDbContext context) : INotificationRetentionRepository
{
    public Task<int> PurgeNotificationsLastOccurredBeforeIncludingSoftDeletedAsync(DateTimeOffset cutoff, CancellationToken cancellationToken) =>
        context.UserNotifications.IgnoreQueryFilters().Where(NotificationRetentionRules.HasLastOccurredBefore(cutoff)).ExecuteDeleteAsync(cancellationToken);

    public Task<int> PurgeInboxEntriesReceivedBeforeIncludingSoftDeletedAsync(DateTimeOffset cutoff, CancellationToken cancellationToken) =>
        context.NotificationInboxEntries.IgnoreQueryFilters().Where(entry => entry.ReceivedOn < cutoff).ExecuteDeleteAsync(cancellationToken);

    public Task<int> PurgePublishedOutboxMessagesBeforeIncludingSoftDeletedAsync(DateTimeOffset cutoff, CancellationToken cancellationToken) =>
        context.NotificationOutboxMessages.IgnoreQueryFilters().Where(message => message.PublishedOn != null && message.PublishedOn < cutoff).ExecuteDeleteAsync(cancellationToken);
}
