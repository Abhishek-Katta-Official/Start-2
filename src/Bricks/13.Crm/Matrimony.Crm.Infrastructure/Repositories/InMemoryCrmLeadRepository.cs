using System.Collections.Concurrent;
using Matrimony.Crm.Domain.Entities;
using Matrimony.Crm.Domain.Repositories;

namespace Matrimony.Crm.Infrastructure.Repositories;

public sealed class InMemoryCrmLeadRepository : ICrmLeadRepository
{
    private readonly ConcurrentDictionary<Guid, CrmLead> _entities = new();

    public Task AddAsync(CrmLead entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<CrmLead?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<CrmLead>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CrmLead>>(_entities.Values.ToList());
}
