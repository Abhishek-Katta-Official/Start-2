using Matrimony.Reporting.Domain.Entities;

namespace Matrimony.Reporting.Domain.Repositories;

public interface IReportDefinitionRepository
{
    Task AddAsync(ReportDefinition entity, CancellationToken cancellationToken);

    Task<ReportDefinition?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportDefinition>> ListAsync(CancellationToken cancellationToken);
}
