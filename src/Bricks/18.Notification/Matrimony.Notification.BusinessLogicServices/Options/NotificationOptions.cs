namespace Matrimony.Notification.BusinessLogicServices.Options;

public sealed class NotificationOptions
{
    public const string SectionName = "Notification";

    public NotificationChannelOptions Channels { get; set; } = new();

    public string DefaultLocale { get; set; } = "en-IN";

    public NotificationRetryOptions Retry { get; set; } = new();

    public NotificationRetentionOptions Retention { get; set; } = new();
}
