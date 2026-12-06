using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public static class BureauTenantRepositoryExtensions
{
    public static async Task<BureauTenant> RequireAsync(this IBureauTenantRepository repository, Guid tenantId, CancellationToken cancellationToken) =>
        await repository.FindAsync(tenantId, cancellationToken) ?? throw TenantErrors.NotFound();
}
