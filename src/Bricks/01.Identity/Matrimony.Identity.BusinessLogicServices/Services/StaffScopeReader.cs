using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class StaffScopeReader(IAccessControlRepository access, TimeProvider timeProvider) : IStaffScopeReader
{
    public async Task<StaffScope> ReadAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var assignments = (await access.ListAssignmentsAsync(userId, cancellationToken)).Where(item => item.IsEffective(now)).ToList();
        var tenantAccess = (await access.ListTenantAccessAsync(userId, cancellationToken)).Where(item => item.IsEffective(now)).ToList();
        return Combine(assignments, tenantAccess);
    }

    private static StaffScope Combine(IReadOnlyList<UserRoleAssignment> assignments, IReadOnlyList<UserTenantAccess> tenantAccess)
    {
        var tenantIds = assignments.Where(item => item.ScopeType == RoleScope.Tenant).Select(item => item.TenantId)
            .Concat(tenantAccess.Where(item => item.BranchId is null).Select(item => (Guid?)item.TenantId)).OfType<Guid>().Distinct().ToList();
        var branchIds = assignments.Where(item => item.ScopeType == RoleScope.Branch).Select(item => item.BranchId)
            .Concat(tenantAccess.Select(item => item.BranchId)).OfType<Guid>().Distinct().ToList();
        var preferred = tenantAccess.OrderByDescending(item => item.IsDefault).FirstOrDefault();
        var defaultTenant = preferred?.TenantId ?? assignments.Select(item => item.TenantId).FirstOrDefault(id => id is not null);
        return new StaffScope(assignments.Any(item => item.ScopeType == RoleScope.Platform), tenantIds, branchIds, defaultTenant, preferred?.BranchId ?? branchIds.Select(id => (Guid?)id).FirstOrDefault());
    }
}
