using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ChatSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "chat.outbox-sweep";

    public const string SweepCronExpression = "*/10 * * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(ChatOutboxDispatcher.JobName, ChatOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, SweepCronExpression, ChatOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
