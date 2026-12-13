using Matrimony.Integrations.Abstractions.Jobs;

namespace Matrimony.Profile.Tests;

public sealed class FakeBackgroundJobScheduler : IBackgroundJobScheduler
{
    public Task EnqueueAsync(string jobName, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task ScheduleRecurringAsync(string jobName, string cronExpression, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;
}
