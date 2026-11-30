using System.Collections.Concurrent;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class InMemoryNotificationMessageRepository : INotificationMessageRepository
{
    private readonly ConcurrentDictionary<Guid, NotificationMessage> _entities = new();

    public Task AddAsync(NotificationMessage entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<NotificationMessage?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<NotificationMessage>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<NotificationMessage>>(_entities.Values.ToList());
}
