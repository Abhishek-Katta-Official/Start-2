using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Profile.Tests;

public sealed class RecordingNotificationRequestPublisher : INotificationRequestPublisher
{
    public List<NotificationRequest> Requests { get; } = [];

    public Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        return Task.CompletedTask;
    }
}
