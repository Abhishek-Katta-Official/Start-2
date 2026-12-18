using Matrimony.Integrations.Abstractions.Jobs;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeJobScheduler : IBackgroundJobScheduler
{
    public List<string> EnqueuedJobs { get; } = [];

    public Task EnqueueAsync(string jobName, BackgroundWork work, CancellationToken cancellationToken)
    {
        EnqueuedJobs.Add(jobName);
        return Task.CompletedTask;
    }

    public Task ScheduleRecurringAsync(string jobName, string cronExpression, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;
}
