using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class TenantOutboxSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "tenant.outbox-sweep";

    public const string DailyCronExpression = "40 0 * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(TenantOutboxDispatcher.JobName, TenantOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, DailyCronExpression, TenantOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
