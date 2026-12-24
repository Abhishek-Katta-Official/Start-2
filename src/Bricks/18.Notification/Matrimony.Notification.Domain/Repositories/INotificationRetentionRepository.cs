namespace Matrimony.Notification.Domain.Repositories;

public interface INotificationRetentionRepository
{
    Task<int> PurgeNotificationsLastOccurredBeforeIncludingSoftDeletedAsync(DateTimeOffset cutoff, CancellationToken cancellationToken);

    Task<int> PurgeInboxEntriesReceivedBeforeIncludingSoftDeletedAsync(DateTimeOffset cutoff, CancellationToken cancellationToken);

    Task<int> PurgePublishedOutboxMessagesBeforeIncludingSoftDeletedAsync(DateTimeOffset cutoff, CancellationToken cancellationToken);
}
