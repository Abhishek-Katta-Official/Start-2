using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string OutboxSweepJobName = "notification.outbox-sweep";

    public const string EveryMinuteCronExpression = "*/1 * * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(NotificationOutboxDispatcher.JobName, NotificationOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(OutboxSweepJobName, EveryMinuteCronExpression, NotificationOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
