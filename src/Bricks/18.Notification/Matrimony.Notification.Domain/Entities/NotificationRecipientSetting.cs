using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Entities;

public sealed class NotificationRecipientSetting : AuditableEntity
{
    public const int MaximumTimeZoneLength = 64;

    private NotificationRecipientSetting()
    {
    }

    public Guid UserId { get; private set; }

    public int Version { get; private set; }

    public bool QuietHoursEnabled { get; private set; }

    public TimeOnly QuietHoursStart { get; private set; }

    public TimeOnly QuietHoursEnd { get; private set; }

    public string TimeZoneId { get; private set; } = string.Empty;

    public static NotificationRecipientSetting CreateDefault(Guid userId, QuietHoursWindow quietHours) =>
        new() { UserId = userId, QuietHoursEnabled = quietHours.IsEnabled, QuietHoursStart = quietHours.Start, QuietHoursEnd = quietHours.End, TimeZoneId = quietHours.TimeZoneId };

    public QuietHoursWindow ReadQuietHours() => new(QuietHoursEnabled, QuietHoursStart, QuietHoursEnd, TimeZoneId);

    public void ChooseQuietHours(QuietHoursWindow quietHours) =>
        (QuietHoursEnabled, QuietHoursStart, QuietHoursEnd, TimeZoneId) = quietHours.EnsureValid();

    public void AdvanceVersion() => Version++;
}
