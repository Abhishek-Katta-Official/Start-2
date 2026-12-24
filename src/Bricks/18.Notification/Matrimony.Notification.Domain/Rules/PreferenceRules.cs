using Matrimony.Notification.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Rules;

public static class PreferenceRules
{
    private static readonly HashSet<(NotificationCategory Category, DeliveryChannel Channel)> OnByDefault =
    [
        (NotificationCategory.Transactional, DeliveryChannel.Email),
        (NotificationCategory.Transactional, DeliveryChannel.Push),
        (NotificationCategory.Service, DeliveryChannel.InApp),
        (NotificationCategory.Service, DeliveryChannel.Push),
    ];

    public static bool IsLocked(NotificationCategory category, DeliveryChannel channel) =>
        category switch
        {
            NotificationCategory.Security => channel != DeliveryChannel.WhatsApp,
            NotificationCategory.Transactional => channel == DeliveryChannel.InApp,
            _ => false,
        };

    public static bool IsOnByDefault(NotificationCategory category, DeliveryChannel channel) =>
        IsLocked(category, channel) || OnByDefault.Contains((category, channel));

    public static bool IsEnabled(NotificationCategory category, DeliveryChannel channel, bool? choice) =>
        IsLocked(category, channel) || (choice ?? IsOnByDefault(category, channel));

    public static void EnsureChangeable(NotificationCategory category, DeliveryChannel channel, bool isEnabled)
    {
        if (!isEnabled && IsLocked(category, channel)) throw new BusinessRuleException(NotificationErrorCodes.PreferenceLocked, "These alerts are always on for your safety.");
    }

    public static void EnsureVersion(int currentVersion, int? expectedVersion)
    {
        if (currentVersion != expectedVersion) throw new BusinessRuleException(NotificationOutcomeCodes.ConcurrentChange, "These settings changed in another window. Reload to see them.");
    }
}
