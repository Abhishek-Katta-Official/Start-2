using System.Collections.Concurrent;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class InMemoryAbuseReportRepository : IAbuseReportRepository
{
    private readonly ConcurrentDictionary<Guid, AbuseReport> _entities = new();

    public Task AddAsync(AbuseReport entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<AbuseReport?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<AbuseReport>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<AbuseReport>>(_entities.Values.ToList());
}
