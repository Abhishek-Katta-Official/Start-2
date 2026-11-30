using Matrimony.Crm.Domain.Entities;

namespace Matrimony.Crm.Domain.Repositories;

public interface ICrmLeadRepository
{
    Task AddAsync(CrmLead entity, CancellationToken cancellationToken);

    Task<CrmLead?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<CrmLead>> ListAsync(CancellationToken cancellationToken);
}
