using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Entities;

public sealed class NotificationPreference : AuditableEntity
{
    private NotificationPreference()
    {
    }

    public Guid UserId { get; private set; }

    public NotificationCategory Category { get; private set; }

    public DeliveryChannel Channel { get; private set; }

    public bool IsEnabled { get; private set; }

    public static NotificationPreference Create(Guid userId, NotificationCategory category, DeliveryChannel channel, bool isEnabled) =>
        new() { UserId = userId, Category = category, Channel = channel, IsEnabled = isEnabled };

    public void Choose(bool isEnabled)
    {
        PreferenceRules.EnsureChangeable(Category, Channel, isEnabled);
        IsEnabled = isEnabled;
    }
}
