using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Interest.Tests;

public sealed class FakeNotificationRequestPublisher : INotificationRequestPublisher
{
    public List<NotificationRequest> Requests { get; } = [];

    public Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        return Task.CompletedTask;
    }
}
