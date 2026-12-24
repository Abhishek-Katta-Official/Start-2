using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "verification.outbox-sweep";

    public const string HourlySweepCronExpression = "40 * * * *";

    public const string HourlyUpkeepCronExpression = "45 * * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(VerificationOutboxDispatcher.JobName, VerificationOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, HourlySweepCronExpression, VerificationOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(VerificationUpkeepRunner.JobName, HourlyUpkeepCronExpression, VerificationUpkeepRunner.RunDueAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
