namespace Matrimony.Integrations.Abstractions.Realtime;

public interface IRealtimePublisher
{
    Task PublishToUserAsync(Guid userId, RealtimeMessage message, CancellationToken cancellationToken);

    Task PublishToUsersAsync(IReadOnlyCollection<Guid> userIds, RealtimeMessage message, CancellationToken cancellationToken);
}
