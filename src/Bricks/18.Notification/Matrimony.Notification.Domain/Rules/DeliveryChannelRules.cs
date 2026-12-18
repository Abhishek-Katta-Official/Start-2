using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class DeliveryChannelRules
{
    public static IReadOnlyList<DeliveryChannel> Resolve(NotificationTypeDefinition definition, IReadOnlySet<DeliveryChannel> enabledChannels) =>
        definition.DefaultChannels
            .Where(channel => channel == DeliveryChannel.InApp || enabledChannels.Contains(channel))
            .Distinct()
            .ToList();

    public static bool IsExternal(DeliveryChannel channel) => channel != DeliveryChannel.InApp;
}
