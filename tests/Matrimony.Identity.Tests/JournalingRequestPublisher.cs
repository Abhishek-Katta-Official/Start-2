using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Identity.Tests;

public sealed class JournalingRequestPublisher(List<string> journal, bool fails = false) : INotificationRequestPublisher
{
    public List<NotificationRequest> Requests { get; } = [];

    public Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        journal.Add(request.TypeCode);
        Requests.Add(request);
        return fails ? throw new InvalidOperationException("notification unavailable") : Task.CompletedTask;
    }
}
