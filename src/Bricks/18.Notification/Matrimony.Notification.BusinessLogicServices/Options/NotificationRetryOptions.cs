namespace Matrimony.Notification.BusinessLogicServices.Options;

public sealed class NotificationRetryOptions
{
    public int BaseDelaySeconds { get; set; } = 30;

    public int MaxDelaySeconds { get; set; } = 3600;

    public int MaxAttempts { get; set; } = 6;

    public int LeaseSeconds { get; set; } = 120;

    public int SendTimeoutSeconds { get; set; } = 20;
}
