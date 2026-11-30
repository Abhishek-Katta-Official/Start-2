using System.Collections.Concurrent;
using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Repositories;

namespace Matrimony.Matching.Infrastructure.Repositories;

public sealed class InMemoryMatchCandidateRepository : IMatchCandidateRepository
{
    private readonly ConcurrentDictionary<Guid, MatchCandidate> _entities = new();

    public Task AddAsync(MatchCandidate entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<MatchCandidate?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<MatchCandidate>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<MatchCandidate>>(_entities.Values.ToList());
}
