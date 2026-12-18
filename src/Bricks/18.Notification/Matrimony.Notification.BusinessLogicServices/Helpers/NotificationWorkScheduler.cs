using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Notification.BusinessLogicServices.Services;
using Matrimony.Notification.Domain.Repositories;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationWorkScheduler(IBackgroundJobScheduler scheduler)
{
    public async Task ScheduleAfterCommitAsync(NotificationSaveResult result, CancellationToken cancellationToken)
    {
        if (result.HasOutboxMessages) await scheduler.EnqueueAsync(NotificationOutboxDispatcher.JobName, NotificationOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        if (result.HasQueuedDeliveries) await scheduler.EnqueueAsync(NotificationDeliveryWorker.JobName, NotificationDeliveryWorker.RunDueAsync, cancellationToken);
    }
}
