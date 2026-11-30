using System.Collections.Concurrent;
using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Repositories;

namespace Matrimony.Admin.Infrastructure.Repositories;

public sealed class InMemoryAuditEntryRepository : IAuditEntryRepository
{
    private readonly ConcurrentDictionary<Guid, AuditEntry> _entities = new();

    public Task AddAsync(AuditEntry entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<AuditEntry?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<AuditEntry>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<AuditEntry>>(_entities.Values.ToList());
}
