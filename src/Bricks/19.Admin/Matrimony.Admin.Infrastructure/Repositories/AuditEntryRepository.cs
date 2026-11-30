using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Admin.Infrastructure.Repositories;

public sealed class AuditEntryRepository(AdminDbContext context) : IAuditEntryRepository
{
    public async Task AddAsync(AuditEntry entity, CancellationToken cancellationToken)
    {
        context.AuditEntries.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<AuditEntry?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.AuditEntries.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<AuditEntry>> ListAsync(CancellationToken cancellationToken) =>
        await context.AuditEntries
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
