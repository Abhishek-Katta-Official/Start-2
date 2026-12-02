using Matrimony.SharedKernel.Directory;
using Matrimony.Tenant.Domain.Repositories;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class TenantDirectory(IBureauTenantRepository repository) : ITenantDirectory
{
    public async Task<bool> IsActiveTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await repository.FindAsync(tenantId, cancellationToken) is { IsActive: true };
}
