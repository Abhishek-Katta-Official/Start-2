using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class DeliverySender(INotificationDispatcher dispatcher)
{
    public async Task<DeliveryAttemptResult> SendAsync(UserNotification notification, NotificationDelivery delivery, CancellationToken cancellationToken)
    {
        try
        {
            return (await dispatcher.DispatchAsync(notification.MapToMessage(delivery), cancellationToken)).MapToAttemptResult();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return DeliveryAttemptResult.Unavailable;
        }
    }
}
