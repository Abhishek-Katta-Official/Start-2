using Matrimony.Integrations.Abstractions.Jobs;
using Microsoft.Extensions.Hosting;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class PrivacySafetySchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string SweepJobName = "privacy-safety.outbox-sweep";

    public const string HourlySweepCronExpression = "25 * * * *";

    public const string HourlyExpiryCronExpression = "35 * * * *";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await scheduler.EnqueueAsync(PrivacySafetyOutboxDispatcher.JobName, PrivacySafetyOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(SweepJobName, HourlySweepCronExpression, PrivacySafetyOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        await scheduler.EnqueueAsync(RegistrationConsentBackfill.JobName, RegistrationConsentBackfill.RunOnceAsync, cancellationToken);
        await scheduler.ScheduleRecurringAsync(RestrictionExpiryRunner.JobName, HourlyExpiryCronExpression, RestrictionExpiryRunner.ExpireDueAsync, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
