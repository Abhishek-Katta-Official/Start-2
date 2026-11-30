using Matrimony.Reporting.Domain.Entities;
using Matrimony.Reporting.Domain.Repositories;
using Matrimony.Reporting.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Reporting.Infrastructure.Repositories;

public sealed class ReportDefinitionRepository(ReportingDbContext context) : IReportDefinitionRepository
{
    public async Task AddAsync(ReportDefinition entity, CancellationToken cancellationToken)
    {
        context.ReportDefinitions.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<ReportDefinition?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.ReportDefinitions.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ReportDefinition>> ListAsync(CancellationToken cancellationToken) =>
        await context.ReportDefinitions
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
