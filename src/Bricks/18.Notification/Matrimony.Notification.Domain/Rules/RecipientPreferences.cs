using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public sealed record RecipientPreferences(NotificationRecipientSetting Setting, IReadOnlyList<NotificationPreference> Choices)
{
    public bool IsEnabled(NotificationCategory category, DeliveryChannel channel) =>
        PreferenceRules.IsEnabled(category, channel, Choices.FirstOrDefault(choice => choice.Category == category && choice.Channel == channel)?.IsEnabled);

    public bool IsOptedIn(NotificationCategory category, DeliveryChannel channel) =>
        IsEnabled(category, channel) && !PreferenceRules.IsOnByDefault(category, channel);
}
