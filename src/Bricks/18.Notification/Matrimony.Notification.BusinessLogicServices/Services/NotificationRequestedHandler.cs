using Matrimony.Integrations.Abstractions.Messaging;
using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Mappers;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationRequestedHandler(NotificationIntake intake) : IIntegrationEventHandler
{
    public const string InboxSubscriberName = "notification.inbox";

    public string EventType => NotificationIntegrationEventTypes.NotificationRequested;

    public string SubscriberName => InboxSubscriberName;

    public Task HandleAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken) =>
        intake.ReceiveAsync(integrationEvent.EventId, integrationEvent.MapToNotificationRequest(), cancellationToken);
}
