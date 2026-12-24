using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "branch.outbox-sweep";
    public const string HourlySweepCronExpression = "11 * * * *";
    public const string HourlyUpkeepCronExpression = "41 * * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(BranchOutboxDispatcher.JobName, BranchOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, HourlySweepCronExpression, BranchOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(BranchUpkeepRunner.JobName, HourlyUpkeepCronExpression, BranchUpkeepRunner.RunDueAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
