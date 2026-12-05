using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string ReminderJobName = "shortlist.reminders-due";

    public const string SweepJobName = "shortlist.outbox-sweep";

    public const string ReminderCronExpression = "*/5 * * * *";

    public const string SweepCronExpression = "30 2 * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(ShortlistOutboxDispatcher.JobName, ShortlistOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(ReminderJobName, ReminderCronExpression, SendDueRemindersAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, SweepCronExpression, ShortlistOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public static Task SendDueRemindersAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IShortlistMaintenanceService>().SendDueRemindersAsync(cancellationToken);
}
