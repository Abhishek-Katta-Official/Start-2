using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Integrations.Notifications;

public sealed class NotificationDispatcher(IEnumerable<INotificationChannel> channels) : INotificationDispatcher
{
    public Task<NotificationReceipt> DispatchAsync(NotificationMessage message, CancellationToken cancellationToken) =>
        channels.FirstOrDefault(channel => channel.Kind == message.Channel) is { } channel
            ? channel.SendAsync(message, cancellationToken)
            : throw new InvalidOperationException($"No notification channel is registered for {message.Channel}.");
}
