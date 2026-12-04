using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string BackfillJobName = "interest.connection-backfill";

    public const string SweepJobName = "interest.outbox-sweep";

    public const string DailyJobName = "interest.daily-maintenance";

    public const string HourlyCronExpression = "15 * * * *";

    public const string DailyCronExpression = "0 1 * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(BackfillJobName, BackfillAsync, cancellationToken);
        await scheduler.EnqueueAsync(InterestOutboxDispatcher.JobName, InterestOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, HourlyCronExpression, InterestOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(DailyJobName, DailyCronExpression, RunDailyAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public static async Task RunDailyAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var maintenance = services.GetRequiredService<IInterestMaintenanceService>();
        await maintenance.ExpireDueAsync(cancellationToken);
        await maintenance.RemindDueAsync(cancellationToken);
        await maintenance.SweepBlockedAsync(cancellationToken);
    }

    private static Task BackfillAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IInterestMaintenanceService>().BackfillConnectionsAsync(cancellationToken);
}
