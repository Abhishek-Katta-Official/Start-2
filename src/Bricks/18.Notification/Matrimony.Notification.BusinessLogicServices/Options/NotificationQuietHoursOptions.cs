namespace Matrimony.Notification.BusinessLogicServices.Options;

public sealed class NotificationQuietHoursOptions
{
    public bool IsEnabledByDefault { get; set; } = true;

    public TimeOnly DefaultStart { get; set; } = new(22, 0);

    public TimeOnly DefaultEnd { get; set; } = new(7, 0);
}
