using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Chat.Tests;

public sealed class FakeNotificationRequestPublisher(bool fails = false) : INotificationRequestPublisher
{
    public List<NotificationRequest> Requests { get; } = [];

    public Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken)
    {
        if (fails) throw new InvalidOperationException("notification unavailable");
        Requests.Add(request);
        return Task.CompletedTask;
    }
}
