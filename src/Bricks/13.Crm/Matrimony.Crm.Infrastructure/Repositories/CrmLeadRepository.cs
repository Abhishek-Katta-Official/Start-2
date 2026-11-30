using Matrimony.Crm.Domain.Entities;
using Matrimony.Crm.Domain.Repositories;
using Matrimony.Crm.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Crm.Infrastructure.Repositories;

public sealed class CrmLeadRepository(CrmDbContext context) : ICrmLeadRepository
{
    public async Task AddAsync(CrmLead entity, CancellationToken cancellationToken)
    {
        context.CrmLeads.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<CrmLead?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.CrmLeads.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<CrmLead>> ListAsync(CancellationToken cancellationToken) =>
        await context.CrmLeads
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
