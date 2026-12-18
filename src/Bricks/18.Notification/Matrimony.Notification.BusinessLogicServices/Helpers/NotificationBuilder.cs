using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationBuilder(INotificationNumberSequence numbers, NotificationContentComposer composer)
{
    public async Task<UserNotification> BuildAsync(NotificationRequest request, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var payloadJson = request.MapToPayloadJson();
        var definition = NotificationRequestRules.EnsureAcceptable(request, payloadJson);
        var composed = await composer.ComposeAsync(definition, request, cancellationToken);
        var notification = UserNotification.Create(await numbers.NextAsync(cancellationToken), request, definition, payloadJson, composed.InApp, now);
        notification.AddDeliveries(composed.Deliveries, now);
        return notification;
    }
}
