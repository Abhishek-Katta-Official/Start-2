using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FlakyNotificationRequestPublisher(params Guid[] failingRecipients) : INotificationRequestPublisher
{
    public List<NotificationRequest> Requests { get; } = [];

    public Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken)
    {
        if (failingRecipients.Contains(request.RecipientUserId)) throw new InvalidOperationException("notification unavailable");
        Requests.Add(request);
        return Task.CompletedTask;
    }
}
