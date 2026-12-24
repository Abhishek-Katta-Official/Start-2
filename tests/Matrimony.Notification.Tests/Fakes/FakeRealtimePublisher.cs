using Matrimony.Integrations.Abstractions.Realtime;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeRealtimePublisher : IRealtimePublisher
{
    public List<(Guid UserId, RealtimeMessage Message)> Published { get; } = [];

    public bool Throws { get; set; }

    public Task PublishToUserAsync(Guid userId, RealtimeMessage message, CancellationToken cancellationToken)
    {
        if (Throws) throw new InvalidOperationException("hub down");
        Published.Add((userId, message));
        return Task.CompletedTask;
    }

    public Task PublishToUsersAsync(IReadOnlyCollection<Guid> userIds, RealtimeMessage message, CancellationToken cancellationToken) =>
        Task.WhenAll(userIds.Select(userId => PublishToUserAsync(userId, message, cancellationToken)));
}
