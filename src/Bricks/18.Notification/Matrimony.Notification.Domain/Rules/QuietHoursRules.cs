using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class QuietHoursRules
{
    private static readonly HashSet<DeliveryChannel> InterruptingChannels = [DeliveryChannel.Push, DeliveryChannel.Sms, DeliveryChannel.WhatsApp];

    private static readonly HashSet<NotificationCategory> DeferrableCategories = [NotificationCategory.Service, NotificationCategory.Marketing];

    public static bool IsDeferrable(NotificationCategory category, NotificationPriority priority, DeliveryChannel channel) =>
        InterruptingChannels.Contains(channel) && DeferrableCategories.Contains(category) && priority != NotificationPriority.Urgent;

    public static DateTimeOffset FindSendTime(QuietHoursWindow quietHours, NotificationCategory category, NotificationPriority priority, DeliveryChannel channel, DateTimeOffset now) =>
        IsDeferrable(category, priority, channel) ? quietHours.NextAllowedOn(now) : now;
}
