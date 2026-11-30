using System.Collections.Concurrent;
using Matrimony.Reporting.Domain.Entities;
using Matrimony.Reporting.Domain.Repositories;

namespace Matrimony.Reporting.Infrastructure.Repositories;

public sealed class InMemoryReportDefinitionRepository : IReportDefinitionRepository
{
    private readonly ConcurrentDictionary<Guid, ReportDefinition> _entities = new();

    public Task AddAsync(ReportDefinition entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<ReportDefinition?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<ReportDefinition>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ReportDefinition>>(_entities.Values.ToList());
}
