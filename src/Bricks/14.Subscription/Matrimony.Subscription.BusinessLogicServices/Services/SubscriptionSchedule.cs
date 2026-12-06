using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class SubscriptionSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "subscription.outbox-sweep";

    public const string HourlySweepCronExpression = "45 * * * *";

    public const string HourlyExpiryCronExpression = "5 * * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(SubscriptionOutboxDispatcher.JobName, SubscriptionOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, HourlySweepCronExpression, SubscriptionOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SubscriptionExpiryRunner.JobName, HourlyExpiryCronExpression, SubscriptionExpiryRunner.ExpireDueAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
