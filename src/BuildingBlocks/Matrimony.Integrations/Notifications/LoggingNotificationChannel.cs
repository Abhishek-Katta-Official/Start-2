using Matrimony.Integrations.Abstractions.Notifications;
using Microsoft.Extensions.Logging;

namespace Matrimony.Integrations.Notifications;

public sealed class LoggingNotificationChannel(NotificationChannelKind kind, ILogger<LoggingNotificationChannel> logger)
    : INotificationChannel
{
    public NotificationChannelKind Kind => kind;

    public Task<NotificationReceipt> SendAsync(NotificationMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation("{Channel} to {Recipient}: {Template} {@Values}", kind, message.Recipient, message.TemplateCode, message.Values);
        return Task.FromResult(new NotificationReceipt("Log", Guid.CreateVersion7().ToString("N"), true));
    }
}
