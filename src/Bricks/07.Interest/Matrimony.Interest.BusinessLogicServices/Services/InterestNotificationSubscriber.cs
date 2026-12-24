using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestNotificationSubscriber(INotificationRequestPublisher publisher) : IInterestEventSubscriber
{
    public async Task HandleAsync(InterestEventEnvelope interestEvent, CancellationToken cancellationToken)
    {
        if (InterestAlertRoutes.Find(interestEvent) is not { } route) return;
        if ((route.ToSender ? interestEvent.SenderUserId : interestEvent.ReceiverUserId) is not { } recipientUserId) return;
        await publisher.PublishAsync(interestEvent.MapToNotificationRequest(route, recipientUserId), cancellationToken);
    }
}
