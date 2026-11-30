using Matrimony.Tenant.Domain.Entities;

namespace Matrimony.Tenant.Domain.Repositories;

public interface IBureauTenantRepository
{
    Task AddAsync(BureauTenant entity, CancellationToken cancellationToken);

    Task<BureauTenant?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauTenant>> ListAsync(CancellationToken cancellationToken);
}
