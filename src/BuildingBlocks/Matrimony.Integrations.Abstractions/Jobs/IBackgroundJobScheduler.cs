namespace Matrimony.Integrations.Abstractions.Jobs;

public interface IBackgroundJobScheduler
{
    Task EnqueueAsync(string jobName, BackgroundWork work, CancellationToken cancellationToken);

    Task ScheduleRecurringAsync(string jobName, string cronExpression, BackgroundWork work, CancellationToken cancellationToken);
}
