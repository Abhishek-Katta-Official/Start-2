using System.Collections.Concurrent;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;

namespace Matrimony.Search.Infrastructure.Repositories;

public sealed class InMemorySavedSearchRepository : ISavedSearchRepository
{
    private readonly ConcurrentDictionary<Guid, SavedSearch> _entities = new();

    public Task AddAsync(SavedSearch entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<SavedSearch?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<SavedSearch>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<SavedSearch>>(_entities.Values.ToList());
}
