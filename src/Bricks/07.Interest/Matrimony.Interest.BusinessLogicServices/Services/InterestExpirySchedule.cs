using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestExpirySchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string JobName = "interest.daily-expiry";

    public const string CronExpression = "0 1 * * *";

    public Task StartAsync(CancellationToken cancellationToken) =>
        scheduler.ScheduleRecurringAsync(JobName, CronExpression, ExpireDueAsync, cancellationToken);

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static Task ExpireDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IInterestService>().ExpireDueAsync(cancellationToken);
}
