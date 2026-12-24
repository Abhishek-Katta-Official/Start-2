using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationRealtimeRelay(IUserNotificationRepository notifications, IRealtimePublisher realtime, ILogger<NotificationRealtimeRelay> logger)
{
    public async Task RelayAsync(NotificationOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            if (message.IsShownInCentre()) await realtime.PublishToUserAsync(message.RecipientUserId, message.MapToHint(await notifications.CountUnreadAsync(message.RecipientUserId, cancellationToken)), cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "The live update for {EventType} {MessageId} was not sent; open portals catch up by polling", message.EventType, message.Id);
        }
    }
}
