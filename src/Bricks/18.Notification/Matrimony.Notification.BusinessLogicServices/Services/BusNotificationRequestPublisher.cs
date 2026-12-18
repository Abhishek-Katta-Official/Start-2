using Matrimony.Integrations.Abstractions.Messaging;
using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class BusNotificationRequestPublisher(IEventBus eventBus) : INotificationRequestPublisher
{
    public Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken) =>
        eventBus.PublishAsync(request.MapToIntegrationEvent(request.ToEventId()), cancellationToken);
}
