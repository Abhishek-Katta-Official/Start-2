using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Integrations.Notifications.Helpers;
using Microsoft.Extensions.Logging;

namespace Matrimony.Integrations.Notifications;

public sealed class LoggingNotificationChannel(NotificationChannelKind kind, ILogger<LoggingNotificationChannel> logger)
    : INotificationChannel
{
    public const string Provider = "Log";

    public NotificationChannelKind Kind => kind;

    public Task<NotificationReceipt> SendAsync(NotificationMessage message, CancellationToken cancellationToken) =>
        Task.FromResult(RecipientValidator.IsDeliverable(kind, message.Recipient) ? Accept(message) : Refuse(message));

    private NotificationReceipt Accept(NotificationMessage message)
    {
        logger.LogInformation("{Channel} notification {Template} to {Recipient} with {ValueCount} values", kind, message.TemplateCode, RecipientMask.Mask(message.Recipient), message.Values.Count);
        return new NotificationReceipt(Provider, Guid.CreateVersion7().ToString("N"), true);
    }

    private NotificationReceipt Refuse(NotificationMessage message)
    {
        logger.LogWarning("{Channel} notification {Template} refused: the recipient {Recipient} is not deliverable", kind, message.TemplateCode, RecipientMask.Mask(message.Recipient));
        return ProviderFailureClassifier.InvalidRecipient.ToReceipt(Provider);
    }
}
