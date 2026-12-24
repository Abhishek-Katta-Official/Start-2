namespace Matrimony.Notification.BusinessLogicServices.Options;

public sealed class NotificationOptions
{
    public const string SectionName = "Notification";

    public NotificationChannelOptions Channels { get; set; } = new();

    public string DefaultLocale { get; set; } = "en-IN";

    public string DefaultTimeZone { get; set; } = "Asia/Kolkata";

    public NotificationQuietHoursOptions QuietHours { get; set; } = new();

    public NotificationRetryOptions Retry { get; set; } = new();

    public NotificationRetentionOptions Retention { get; set; } = new();
}
