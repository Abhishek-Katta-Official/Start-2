using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationBuilder(INotificationNumberSequence numbers, EnabledChannelReader channels)
{
    public async Task<UserNotification> BuildAsync(NotificationRequest request, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var payloadJson = request.MapToPayloadJson();
        var definition = NotificationRequestRules.EnsureAcceptable(request, payloadJson);
        var notification = UserNotification.Create(await numbers.NextAsync(cancellationToken), request, definition, payloadJson, now);
        notification.AddDeliveries(DeliveryChannelRules.Resolve(definition, channels.Read()), now);
        return notification;
    }
}
