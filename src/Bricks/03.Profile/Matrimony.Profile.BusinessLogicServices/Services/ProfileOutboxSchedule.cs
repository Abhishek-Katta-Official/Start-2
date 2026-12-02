using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileOutboxSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "profile.outbox-sweep";

    public const string HourlyCronExpression = "15 * * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(ProfileOutboxDispatcher.JobName, ProfileOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.EnqueueAsync(ProfileMetricsBackfill.JobName, ProfileMetricsBackfill.RefreshPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, HourlyCronExpression, ProfileOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
