using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberOutboxSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "member.outbox-sweep";

    public const string DailyCronExpression = "30 0 * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(MemberOutboxDispatcher.JobName, MemberOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, DailyCronExpression, MemberOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
