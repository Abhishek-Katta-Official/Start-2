using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class PaymentSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "payment.outbox-sweep";

    public const string SweepCronExpression = "*/10 * * * *";

    public const string ExpiryCronExpression = "*/15 * * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(PaymentOutboxDispatcher.JobName, PaymentOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, SweepCronExpression, PaymentOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(PaymentExpiryRunner.JobName, ExpiryCronExpression, PaymentExpiryRunner.ExpireDueAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
