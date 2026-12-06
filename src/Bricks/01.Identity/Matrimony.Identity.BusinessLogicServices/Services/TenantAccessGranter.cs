using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.Domain.Values;
using Matrimony.SharedKernel.Tenancy;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class TenantAccessGranter(IUserAccountRepository users, IAccessControlRepository access, RoleGranter roles, TimeProvider timeProvider) : ITenantAccessGranter
{
    public async Task GrantTenantOwnerAsync(Guid userId, Guid tenantId, Guid? grantedByUserId, CancellationToken cancellationToken)
    {
        var user = await users.FindAsync(userId, cancellationToken) ?? throw IdentityErrors.NotFound("user");
        await GrantRoleAsync(user, tenantId, grantedByUserId, cancellationToken);
        await GrantTenantAccessAsync(userId, tenantId, grantedByUserId, cancellationToken);
        await access.SaveChangesAsync(cancellationToken);
    }

    private async Task GrantRoleAsync(UserAccount user, Guid tenantId, Guid? grantedByUserId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var roleId = DeterministicId.From("role", RoleCatalogue.TenantAdmin);
        var hasRole = (await access.ListAssignmentsAsync(user.Id, cancellationToken)).Any(item => item.IsEffective(now) && item.RoleId == roleId && item.TenantId == tenantId);
        if (!hasRole) await roles.GrantAsync(user, RoleCatalogue.TenantAdmin, new AccessScope(RoleScope.Tenant, tenantId, null), grantedByUserId, null, cancellationToken);
    }

    private async Task GrantTenantAccessAsync(Guid userId, Guid tenantId, Guid? grantedByUserId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var existing = (await access.ListTenantAccessAsync(userId, cancellationToken)).Where(item => item.IsEffective(now)).ToList();
        if (!existing.Any(item => item.TenantId == tenantId && item.BranchId is null)) access.Add(UserTenantAccess.Grant(userId, tenantId, null, !existing.Any(item => item.IsDefault), grantedByUserId, now, null));
    }
}
