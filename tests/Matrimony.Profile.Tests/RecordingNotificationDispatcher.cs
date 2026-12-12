using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Profile.Tests;

public sealed class RecordingNotificationDispatcher : INotificationDispatcher
{
    public List<NotificationMessage> Sent { get; } = [];

    public Task<NotificationReceipt> DispatchAsync(NotificationMessage message, CancellationToken cancellationToken)
    {
        Sent.Add(message);
        return Task.FromResult(new NotificationReceipt("test", Guid.NewGuid().ToString(), true));
    }
}
