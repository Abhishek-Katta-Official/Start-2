using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationRetentionJob(INotificationRetentionRepository retention, IOptions<NotificationOptions> options, TimeProvider timeProvider)
{
    public const string JobName = "notification.retention";

    public const string DailyCronExpression = "0 3 * * *";

    public static Task RunScheduledAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<NotificationRetentionJob>().RunAsync(cancellationToken);

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var notifications = await retention.PurgeNotificationsLastOccurredBeforeIncludingSoftDeletedAsync(now.AddDays(-options.Value.Retention.Days), cancellationToken);
        var inbox = await retention.PurgeInboxEntriesReceivedBeforeIncludingSoftDeletedAsync(now.AddDays(-options.Value.Retention.InboxDays), cancellationToken);
        var outbox = await retention.PurgePublishedOutboxMessagesBeforeIncludingSoftDeletedAsync(now.AddDays(-options.Value.Retention.InboxDays), cancellationToken);
        return notifications + inbox + outbox;
    }
}
