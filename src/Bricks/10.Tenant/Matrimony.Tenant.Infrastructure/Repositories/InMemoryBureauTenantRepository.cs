using System.Collections.Concurrent;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;

namespace Matrimony.Tenant.Infrastructure.Repositories;

public sealed class InMemoryBureauTenantRepository : IBureauTenantRepository
{
    private readonly ConcurrentDictionary<Guid, BureauTenant> _entities = new();

    public Task AddAsync(BureauTenant entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<BureauTenant?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<BureauTenant>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<BureauTenant>>(_entities.Values.ToList());
}
