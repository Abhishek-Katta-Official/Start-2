using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Matrimony.Integrations.Jobs;

public sealed class InProcessBackgroundJobScheduler(IServiceScopeFactory scopes, ILogger<InProcessBackgroundJobScheduler> logger)
    : IBackgroundJobScheduler
{
    public Task EnqueueAsync(string jobName, BackgroundWork work, CancellationToken cancellationToken)
    {
        _ = Task.Run(() => RunSafelyAsync(jobName, work), CancellationToken.None);
        return Task.CompletedTask;
    }

    public Task ScheduleRecurringAsync(string jobName, string cronExpression, BackgroundWork work, CancellationToken cancellationToken)
    {
        if (RecurringScheduleReader.Read(cronExpression) is not { } schedule)
        {
            logger.LogWarning("Recurring job {Job} ({Cron}) is not scheduled: the in-process adapter runs only daily 'm h * * *', hourly 'm * * * *' and '*/n * * * *' schedules; plug in Hangfire.", jobName, cronExpression);
            return Task.CompletedTask;
        }
        _ = Task.Run(() => RunRecurringAsync(jobName, schedule, work), CancellationToken.None);
        logger.LogInformation("Recurring job {Job} runs {Schedule} in process", jobName, schedule.Description);
        return Task.CompletedTask;
    }

    private async Task RunRecurringAsync(string jobName, IRecurringSchedule schedule, BackgroundWork work)
    {
        while (true)
        {
            await Task.Delay(schedule.CalculateDelayUntilNextRun(DateTimeOffset.UtcNow));
            await RunSafelyAsync(jobName, work);
        }
    }

    private async Task RunSafelyAsync(string jobName, BackgroundWork work)
    {
        try
        {
            await RunAsync(jobName, work);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Background job {Job} failed", jobName);
        }
    }

    private async Task RunAsync(string jobName, BackgroundWork work)
    {
        await using var scope = scopes.CreateAsyncScope();
        await work(scope.ServiceProvider, CancellationToken.None);
        logger.LogInformation("Background job {Job} finished", jobName);
    }
}
