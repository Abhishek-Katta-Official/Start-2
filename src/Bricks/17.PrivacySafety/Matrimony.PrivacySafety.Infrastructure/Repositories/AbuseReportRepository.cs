using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class AbuseReportRepository(PrivacySafetyDbContext context) : IAbuseReportRepository
{
    public async Task AddAsync(AbuseReport entity, CancellationToken cancellationToken)
    {
        context.AbuseReports.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<AbuseReport?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.AbuseReports.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<AbuseReport>> ListAsync(CancellationToken cancellationToken) =>
        await context.AbuseReports
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
