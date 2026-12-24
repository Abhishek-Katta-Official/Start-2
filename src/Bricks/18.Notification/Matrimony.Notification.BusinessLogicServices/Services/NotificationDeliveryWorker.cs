using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationDeliveryWorker(INotificationDeliveryRepository deliveries, IServiceScopeFactory scopes, TimeProvider timeProvider, ILogger<NotificationDeliveryWorker> logger)
{
    public const string JobName = "notification.delivery-worker";

    public const int BatchSize = 50;

    public static Task RunDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<NotificationDeliveryWorker>().RunAsync(cancellationToken);

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var notificationIds = await deliveries.ListNotificationIdsWithDueDeliveriesAsync(timeProvider.GetUtcNow(), BatchSize, cancellationToken);
        foreach (var notificationId in notificationIds) await ProcessSafelyAsync(notificationId, cancellationToken);
        return notificationIds.Count;
    }

    private async Task ProcessSafelyAsync(Guid notificationId, CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<NotificationDeliveryProcessor>().ProcessAsync(notificationId, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Notification {NotificationId} could not be processed; it stays queued and is tried again", notificationId);
        }
    }
}
