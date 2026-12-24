using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class DeliveryGate(RecipientPreferenceReader preferences, ConsentGate consent)
{
    public async Task<DeliveryDecision> DecideAsync(UserNotification notification, DeliveryChannel channel, CancellationToken cancellationToken)
    {
        var recipient = await preferences.ReadAsync(notification.RecipientUserId, cancellationToken);
        if (!recipient.IsEnabled(notification.Category, channel)) return DeliveryDecision.Suppress(DeliveryFailureCodes.PreferenceOff);
        return await consent.IsOpenAsync(notification.RecipientUserId, notification.Category, channel, cancellationToken) ? DeliveryDecision.Send : DeliveryDecision.Suppress(DeliveryFailureCodes.ConsentMissing);
    }
}
