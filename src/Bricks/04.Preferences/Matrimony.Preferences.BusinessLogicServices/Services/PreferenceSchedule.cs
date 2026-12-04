using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "preferences.outbox-sweep";

    public const string HourlyCronExpression = "20 * * * *";

    public const string DailyExpiryCronExpression = "30 0 * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(PreferenceLegacyImporter.JobName, PreferenceLegacyImporter.ImportPendingAsync, cancellationToken);
        await scheduler.EnqueueAsync(PreferenceOutboxDispatcher.JobName, PreferenceOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, HourlyCronExpression, PreferenceOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(PreferenceExpiryRunner.JobName, DailyExpiryCronExpression, PreferenceExpiryRunner.ExpireDueAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
