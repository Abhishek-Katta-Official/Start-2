using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class DeliveryChannelRules
{
    public static IReadOnlyList<DeliveryChannel> Resolve(NotificationTypeDefinition definition, IReadOnlySet<DeliveryChannel> enabledChannels, RecipientPreferences preferences) =>
        ListOffered(enabledChannels)
            .Where(channel => IsNamed(definition, channel, preferences) && preferences.IsEnabled(definition.Category, channel))
            .ToList();

    public static IReadOnlyList<DeliveryChannel> ListOffered(IReadOnlySet<DeliveryChannel> enabledChannels) =>
        Enum.GetValues<DeliveryChannel>().Where(channel => channel == DeliveryChannel.InApp || enabledChannels.Contains(channel)).ToList();

    public static bool IsExternal(DeliveryChannel channel) => channel != DeliveryChannel.InApp;

    private static bool IsNamed(NotificationTypeDefinition definition, DeliveryChannel channel, RecipientPreferences preferences) =>
        definition.DefaultChannels.Contains(channel)
        || (definition.DefaultChannels.Any(IsExternal) && preferences.IsOptedIn(definition.Category, channel));
}
