using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationBuilder(INotificationNumberSequence numbers, NotificationContentComposer composer)
{
    public async Task<UserNotification> BuildAsync(IntakeContext context, CancellationToken cancellationToken)
    {
        var composed = await composer.ComposeAsync(context, cancellationToken);
        var notification = UserNotification.Create(await numbers.NextAsync(cancellationToken), context.Request, context.Definition, context.PayloadJson, composed.InApp, context.Now);
        notification.AddDeliveries(composed.Deliveries, context.QuietHours, context.Now);
        return notification;
    }
}
