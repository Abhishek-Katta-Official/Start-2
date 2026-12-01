using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Matrimony.Matching.BusinessLogicServices.Services;

public sealed class DailyRecalculationSchedule(IBackgroundJobScheduler scheduler) : IHostedService
{
    public const string JobName = "matching.daily-recalculation";

    public const string CronExpression = "0 2 * * *";

    public Task StartAsync(CancellationToken cancellationToken) =>
        scheduler.ScheduleRecurringAsync(JobName, CronExpression, RecalculateAllAsync, cancellationToken);

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static Task RecalculateAllAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IMatchRecalculationService>().RecalculateAllAsync(cancellationToken);
}
