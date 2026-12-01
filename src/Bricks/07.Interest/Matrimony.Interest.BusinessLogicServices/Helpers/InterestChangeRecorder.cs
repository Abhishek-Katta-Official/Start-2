using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestChangeRecorder(IInterestRequestRepository interests, INotificationDispatcher notifications)
{
    public async Task SaveAsync(InterestRequest interest, CancellationToken cancellationToken)
    {
        await interests.SaveChangesAsync(cancellationToken);
        if (DescribeNotification(interest) is { } notification)
        {
            await notifications.DispatchAsync(notification, cancellationToken);
        }
    }

    private static NotificationMessage? DescribeNotification(InterestRequest interest) =>
        interest.Status switch
        {
            InterestRequestStatus.Sent => Notify(interest.ReceiverUserId, NotificationTemplateCodes.InterestReceived, interest),
            InterestRequestStatus.Accepted => Notify(interest.SenderUserId, NotificationTemplateCodes.InterestAccepted, interest),
            InterestRequestStatus.Declined => Notify(interest.SenderUserId, NotificationTemplateCodes.InterestDeclined, interest),
            _ => null,
        };

    private static NotificationMessage Notify(Guid recipientUserId, string templateCode, InterestRequest interest) =>
        new(NotificationChannelKind.InApp, recipientUserId.ToString(), templateCode, new Dictionary<string, string>
        {
            ["interestId"] = interest.Id.ToString(),
            ["senderUserId"] = interest.SenderUserId.ToString(),
            ["receiverUserId"] = interest.ReceiverUserId.ToString(),
        });
}
