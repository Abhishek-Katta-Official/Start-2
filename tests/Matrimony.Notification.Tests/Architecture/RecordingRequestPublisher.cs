using System.Text.Json;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Tests.Architecture;

public sealed class RecordingRequestPublisher : INotificationRequestPublisher
{
    public List<NotificationRequest> Requests { get; } = [];

    public Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken)
    {
        NotificationRequestRules.EnsureAcceptable(request, JsonSerializer.Serialize(request.Variables));
        Requests.Add(request);
        return Task.CompletedTask;
    }
}
