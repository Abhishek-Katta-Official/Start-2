using Matrimony.Integrations.Abstractions.Realtime;

namespace Matrimony.Integrations.Realtime;

public sealed class NullRealtimePublisher : IRealtimePublisher
{
    public Task PublishToUserAsync(Guid userId, RealtimeMessage message, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task PublishToUsersAsync(IReadOnlyCollection<Guid> userIds, RealtimeMessage message, CancellationToken cancellationToken) => Task.CompletedTask;
}
