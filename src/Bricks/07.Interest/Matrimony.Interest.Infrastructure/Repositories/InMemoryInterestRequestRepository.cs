using System.Collections.Concurrent;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InMemoryInterestRequestRepository : IInterestRequestRepository
{
    private readonly ConcurrentDictionary<Guid, InterestRequest> _entities = new();

    public Task AddAsync(InterestRequest entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<InterestRequest?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<InterestRequest>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<InterestRequest>>(_entities.Values.ToList());
}
