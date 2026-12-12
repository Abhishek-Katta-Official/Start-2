using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string ReconciliationJobName = "search.index-reconciliation";

    public const string DailyAlertCronExpression = "15 3 * * *";

    public const string DailyPurgeCronExpression = "45 3 * * *";

    public const string DailyReconciliationCronExpression = "0 4 * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(SearchIndexRebuilder.JobName, SearchIndexRebuilder.RebuildAllAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SavedSearchAlertRunner.JobName, DailyAlertCronExpression, SavedSearchAlertRunner.AlertDueAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SearchHistoryPurger.JobName, DailyPurgeCronExpression, SearchHistoryPurger.PurgeExpiredAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SearchActivityRefresher.JobName, SearchActivityRefresher.HourlyCronExpression, SearchActivityRefresher.RefreshRecentlyActiveAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(ReconciliationJobName, DailyReconciliationCronExpression, SearchIndexRebuilder.RebuildAllAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
