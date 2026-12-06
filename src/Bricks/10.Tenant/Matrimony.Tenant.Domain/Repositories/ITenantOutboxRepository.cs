using Matrimony.Tenant.Domain.Entities;

namespace Matrimony.Tenant.Domain.Repositories;

public interface ITenantOutboxRepository
{
    Task<IReadOnlyList<TenantOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
