using Matrimony.Integrations.Abstractions.Realtime;

namespace Matrimony.Chat.Tests;

public sealed class FakeRealtimePublisher : IRealtimePublisher
{
    public List<RealtimeMessage> Messages { get; } = [];

    public List<Guid> Recipients { get; } = [];

    public Task PublishToUserAsync(Guid userId, RealtimeMessage message, CancellationToken cancellationToken) =>
        PublishToUsersAsync([userId], message, cancellationToken);

    public Task PublishToUsersAsync(IReadOnlyCollection<Guid> userIds, RealtimeMessage message, CancellationToken cancellationToken)
    {
        Messages.Add(message);
        Recipients.AddRange(userIds);
        return Task.CompletedTask;
    }
}
