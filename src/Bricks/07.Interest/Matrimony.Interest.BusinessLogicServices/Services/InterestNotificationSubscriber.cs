using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestNotificationSubscriber(INotificationDispatcher notifications) : IInterestEventSubscriber
{
    private static readonly IReadOnlyDictionary<string, (string Template, bool ToSender)> Routes = new Dictionary<string, (string, bool)>
    {
        [InterestEventTypes.InterestCreated] = (NotificationTemplateCodes.InterestReceived, false),
        [InterestEventTypes.InterestAccepted] = (NotificationTemplateCodes.InterestAccepted, true),
        [InterestEventTypes.InterestDeclined] = (NotificationTemplateCodes.InterestDeclined, true),
        [InterestEventTypes.InterestWithdrawn] = (NotificationTemplateCodes.InterestWithdrawn, false),
        [InterestEventTypes.InterestInformationRequested] = (NotificationTemplateCodes.InterestInformationRequested, true),
        [InterestEventTypes.InterestInformationResponded] = (NotificationTemplateCodes.InterestInformationResponded, false),
        [InterestEventTypes.InterestReminderDue] = (NotificationTemplateCodes.InterestReminder, false),
        [InterestEventTypes.InterestExpired] = (NotificationTemplateCodes.InterestExpired, true),
        [InterestEventTypes.InterestCancelled] = (NotificationTemplateCodes.InterestCancelled, true),
    };

    public async Task HandleAsync(InterestEventEnvelope interestEvent, CancellationToken cancellationToken)
    {
        if (!ShouldNotify(interestEvent, out var route) || (route.ToSender ? interestEvent.SenderUserId : interestEvent.ReceiverUserId) is not { } recipientUserId) return;
        await notifications.DispatchAsync(Describe(interestEvent, route.Template, recipientUserId), cancellationToken);
    }

    private static bool ShouldNotify(InterestEventEnvelope interestEvent, out (string Template, bool ToSender) route) =>
        Routes.TryGetValue(interestEvent.EventType, out route)
        && (interestEvent.EventType != InterestEventTypes.InterestCreated || InterestEventEnvelopeReader.ReadText(interestEvent, "Status") == "Pending");

    private static NotificationMessage Describe(InterestEventEnvelope interestEvent, string templateCode, Guid recipientUserId) =>
        new(NotificationChannelKind.InApp, recipientUserId.ToString(), templateCode, new Dictionary<string, string>
        {
            ["interestId"] = interestEvent.InterestId?.ToString() ?? string.Empty,
            ["senderUserId"] = interestEvent.SenderUserId?.ToString() ?? string.Empty,
            ["receiverUserId"] = interestEvent.ReceiverUserId?.ToString() ?? string.Empty,
        });
}
