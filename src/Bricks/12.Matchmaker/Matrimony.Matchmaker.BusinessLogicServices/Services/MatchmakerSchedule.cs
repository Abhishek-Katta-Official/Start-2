using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "matchmaker.outbox-sweep";
    public const string HourlySweepCronExpression = "7 * * * *";
    public const string HourlyUpkeepCronExpression = "52 * * * *";
    public const string HourlyRepairCronExpression = "22 * * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(AssistedMemberImporter.JobName, AssistedMemberImporter.ImportMissingAsync, cancellationToken);
        await scheduler.EnqueueAsync(MatchmakerOutboxDispatcher.JobName, MatchmakerOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, HourlySweepCronExpression, MatchmakerOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(MatchmakerUpkeepRunner.JobName, HourlyUpkeepCronExpression, MatchmakerUpkeepRunner.RunDueAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(AssignmentRepairer.JobName, HourlyRepairCronExpression, AssignmentRepairer.RunDueAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
