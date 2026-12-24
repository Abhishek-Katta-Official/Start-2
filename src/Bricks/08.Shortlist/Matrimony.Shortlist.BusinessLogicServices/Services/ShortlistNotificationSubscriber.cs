using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Notifications;
using Matrimony.SharedKernel.Shortlists;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistNotificationSubscriber(INotificationRequestPublisher publisher) : IShortlistEventSubscriber
{
    public async Task HandleAsync(ShortlistEventEnvelope shortlistEvent, CancellationToken cancellationToken)
    {
        if (shortlistEvent.EventType != ShortlistEventTypes.ShortlistReminderDue) return;
        await publisher.PublishAsync(Describe(shortlistEvent), cancellationToken);
    }

    private static NotificationRequest Describe(ShortlistEventEnvelope shortlistEvent) =>
        new(NotificationSourceModules.Shortlist, shortlistEvent.EventId, shortlistEvent.OwnerUserId, NotificationTemplateCodes.ShortlistReminder, ReadVariables(shortlistEvent), $"/shortlists/{shortlistEvent.ShortlistId}", null, null, null, shortlistEvent.OccurredOn);

    private static Dictionary<string, string> ReadVariables(ShortlistEventEnvelope shortlistEvent)
    {
        var variables = new Dictionary<string, string> { ["shortlistId"] = shortlistEvent.ShortlistId.ToString() };
        if (shortlistEvent.ShortlistItemId is { } shortlistItemId) variables["shortlistItemId"] = shortlistItemId.ToString();
        return variables;
    }
}
