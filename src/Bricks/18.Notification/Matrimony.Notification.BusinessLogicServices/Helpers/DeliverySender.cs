using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Rules;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class DeliverySender(INotificationDispatcher dispatcher, IOptions<NotificationOptions> options)
{
    public async Task<DeliveryAttemptResult> SendAsync(UserNotification notification, NotificationDelivery delivery, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(options.Value.Retry.SendTimeoutSeconds));
        try
        {
            return (await dispatcher.DispatchAsync(notification.MapToMessage(delivery), timeout.Token)).MapToAttemptResult();
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            return DeliveryAttemptResult.Unavailable;
        }
    }
}
