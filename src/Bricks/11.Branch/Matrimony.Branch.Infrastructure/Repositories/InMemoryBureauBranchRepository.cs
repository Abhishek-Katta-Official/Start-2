using System.Collections.Concurrent;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;

namespace Matrimony.Branch.Infrastructure.Repositories;

public sealed class InMemoryBureauBranchRepository : IBureauBranchRepository
{
    private readonly ConcurrentDictionary<Guid, BureauBranch> _entities = new();

    public Task AddAsync(BureauBranch entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<BureauBranch?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<BureauBranch>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<BureauBranch>>(_entities.Values.ToList());
}
