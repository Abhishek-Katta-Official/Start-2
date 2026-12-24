using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class DeliveryGate(RecipientPreferenceReader preferences, ConsentGate consent, TimeProvider timeProvider)
{
    public async Task<DeliveryDecision> DecideAsync(UserNotification notification, DeliveryChannel channel, CancellationToken cancellationToken)
    {
        var recipient = await preferences.ReadAsync(notification.RecipientUserId, cancellationToken);
        if (!recipient.IsEnabled(notification.Category, channel)) return DeliveryDecision.Suppress(DeliveryFailureCodes.PreferenceOff);
        return await consent.IsOpenAsync(notification.RecipientUserId, notification.Category, channel, cancellationToken)
            ? DecideTiming(notification, channel, recipient.Setting.ReadQuietHours())
            : DeliveryDecision.Suppress(DeliveryFailureCodes.ConsentMissing);
    }

    private DeliveryDecision DecideTiming(UserNotification notification, DeliveryChannel channel, QuietHoursWindow quietHours)
    {
        var now = timeProvider.GetUtcNow();
        var sendOn = QuietHoursRules.FindSendTime(quietHours, notification.Category, notification.Priority, channel, now);
        return sendOn > now ? DeliveryDecision.Defer(sendOn) : DeliveryDecision.Send;
    }
}
