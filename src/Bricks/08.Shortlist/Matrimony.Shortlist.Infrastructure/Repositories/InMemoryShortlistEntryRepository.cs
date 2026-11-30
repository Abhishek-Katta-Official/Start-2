using System.Collections.Concurrent;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class InMemoryShortlistEntryRepository : IShortlistEntryRepository
{
    private readonly ConcurrentDictionary<Guid, ShortlistEntry> _entities = new();

    public Task AddAsync(ShortlistEntry entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<ShortlistEntry?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<ShortlistEntry>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ShortlistEntry>>(_entities.Values.ToList());
}
