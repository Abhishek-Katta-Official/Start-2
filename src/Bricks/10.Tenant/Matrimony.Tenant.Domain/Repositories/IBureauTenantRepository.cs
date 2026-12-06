using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Domain.Repositories;

public interface IBureauTenantRepository
{
    void Add(BureauTenant entity);

    Task<BureauTenant?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauTenant>> ListAsync(BureauTenantStatus? status, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListIdsWithStatusAsync(IReadOnlyCollection<Guid> ids, IReadOnlyCollection<BureauTenantStatus> statuses, CancellationToken cancellationToken);
}
