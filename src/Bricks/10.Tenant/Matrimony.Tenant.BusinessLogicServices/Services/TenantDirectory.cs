using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class TenantDirectory(IBureauTenantRepository repository) : ITenantDirectory, ITenantStatusReader
{
    private static readonly BureauTenantStatus[] OperationalStatuses = [BureauTenantStatus.Provisioning, BureauTenantStatus.Active];

    public async Task<bool> IsActiveTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await repository.FindAsync(tenantId, cancellationToken) is { IsActive: true };

    public async Task<IReadOnlyList<Guid>> ListOperationalTenantIdsAsync(IReadOnlyCollection<Guid> tenantIds, CancellationToken cancellationToken) =>
        tenantIds.Count == 0 ? [] : await repository.ListIdsWithStatusAsync(tenantIds, OperationalStatuses, cancellationToken);
}
