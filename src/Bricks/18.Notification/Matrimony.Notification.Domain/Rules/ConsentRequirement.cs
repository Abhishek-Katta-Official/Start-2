using Matrimony.Notification.Domain.Enums;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Notification.Domain.Rules;

public static class ConsentRequirement
{
    public static string? FindPurpose(NotificationCategory category, DeliveryChannel channel) =>
        category != NotificationCategory.Marketing
            ? null
            : channel switch
            {
                DeliveryChannel.Email => MarketingConsentPurposes.Email,
                DeliveryChannel.Sms => MarketingConsentPurposes.Sms,
                DeliveryChannel.WhatsApp => MarketingConsentPurposes.WhatsApp,
                _ => null,
            };
}
