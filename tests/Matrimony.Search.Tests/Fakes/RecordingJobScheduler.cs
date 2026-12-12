using Matrimony.Integrations.Abstractions.Jobs;

namespace Matrimony.Search.Tests.Fakes;

public sealed class RecordingJobScheduler : IBackgroundJobScheduler
{
    public List<string> Enqueued { get; } = [];

    public Task EnqueueAsync(string jobName, BackgroundWork work, CancellationToken cancellationToken)
    {
        Enqueued.Add(jobName);
        return Task.CompletedTask;
    }

    public Task ScheduleRecurringAsync(string jobName, string cronExpression, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;
}
