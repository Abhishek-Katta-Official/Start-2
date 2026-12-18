namespace Matrimony.Notification.BusinessLogicServices.Options;

public sealed class NotificationRetentionOptions
{
    public int Days { get; set; } = 90;

    public int InboxDays { get; set; } = 30;
}
