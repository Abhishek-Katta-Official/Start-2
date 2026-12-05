using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Shortlists;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistNotificationSubscriber(INotificationDispatcher notifications) : IShortlistEventSubscriber
{
    public async Task HandleAsync(ShortlistEventEnvelope shortlistEvent, CancellationToken cancellationToken)
    {
        if (shortlistEvent.EventType != ShortlistEventTypes.ShortlistReminderDue) return;
        var receipt = await notifications.DispatchAsync(Describe(shortlistEvent), cancellationToken);
        if (!receipt.IsAccepted) throw new InvalidOperationException($"The shortlist reminder notification was not accepted by {receipt.Provider}.");
    }

    private static NotificationMessage Describe(ShortlistEventEnvelope shortlistEvent) =>
        new(NotificationChannelKind.InApp, shortlistEvent.OwnerUserId.ToString(), NotificationTemplateCodes.ShortlistReminder, new Dictionary<string, string>
        {
            ["shortlistId"] = shortlistEvent.ShortlistId.ToString(),
            ["shortlistItemId"] = shortlistEvent.ShortlistItemId?.ToString() ?? string.Empty,
        });
}
