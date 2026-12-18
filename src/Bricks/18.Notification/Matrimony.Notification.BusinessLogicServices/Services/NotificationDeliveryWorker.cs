using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationDeliveryWorker(INotificationDeliveryRepository deliveries, NotificationDeliveryProcessor processor, TimeProvider timeProvider)
{
    public const string JobName = "notification.delivery-worker";

    public const int BatchSize = 50;

    public static Task RunDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<NotificationDeliveryWorker>().RunAsync(cancellationToken);

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var notificationIds = await deliveries.ListNotificationIdsWithDueDeliveriesAsync(timeProvider.GetUtcNow(), BatchSize, cancellationToken);
        foreach (var notificationId in notificationIds) await processor.ProcessAsync(notificationId, cancellationToken);
        return notificationIds.Count;
    }
}
