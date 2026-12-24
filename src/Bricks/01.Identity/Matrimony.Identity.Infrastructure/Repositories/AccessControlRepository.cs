using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class AccessControlRepository(IdentityDbContext context) : IAccessControlRepository
{
    public AccessRole Add(AccessRole role) => context.Roles.Add(role).Entity;

    public void Add(RolePermission rolePermission) => context.RolePermissions.Add(rolePermission);

    public void Remove(IEnumerable<RolePermission> rolePermissions) => context.RolePermissions.RemoveRange(rolePermissions);

    public UserRoleAssignment Add(UserRoleAssignment assignment) => context.UserRoles.Add(assignment).Entity;

    public UserPermissionOverride Add(UserPermissionOverride permissionOverride) => context.UserPermissions.Add(permissionOverride).Entity;

    public UserTenantAccess Add(UserTenantAccess access) => context.UserTenantAccess.Add(access).Entity;

    public async Task<IReadOnlyList<AccessRole>> ListRolesAsync(CancellationToken cancellationToken) =>
        await context.Roles.OrderBy(role => role.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AccessPermission>> ListPermissionsAsync(CancellationToken cancellationToken) =>
        await context.Permissions.AsNoTracking().OrderBy(permission => permission.Code).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<RolePermission>> ListRolePermissionsAsync(IReadOnlyCollection<Guid> roleIds, CancellationToken cancellationToken) =>
        await context.RolePermissions.Where(rolePermission => roleIds.Contains(rolePermission.RoleId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UserRoleAssignment>> ListAssignmentsAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.UserRoles.Where(assignment => assignment.UserId == userId).OrderByDescending(assignment => assignment.AssignedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UserPermissionOverride>> ListOverridesAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.UserPermissions.Where(permissionOverride => permissionOverride.UserId == userId).OrderByDescending(permissionOverride => permissionOverride.AssignedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UserTenantAccess>> ListTenantAccessAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.UserTenantAccess.Where(access => access.UserId == userId).OrderByDescending(access => access.GrantedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListUserIdsWithRolesAsync(IReadOnlyCollection<Guid> roleIds, CancellationToken cancellationToken) =>
        await context.UserRoles.Where(assignment => roleIds.Contains(assignment.RoleId) && assignment.IsActive).Select(assignment => assignment.UserId).Distinct().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BranchAccess>> ListBranchAccessAsync(IReadOnlyCollection<Guid> branchIds, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var assigned = await ReadRoleHoldersAsync(branchIds, now, cancellationToken);
        var granted = await ReadGrantedAsync(branchIds, now, cancellationToken);
        return assigned.Concat(granted).DistinctBy(access => (access.UserId, access.BranchId)).ToList();
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    private Task<List<BranchAccess>> ReadRoleHoldersAsync(IReadOnlyCollection<Guid> branchIds, DateTimeOffset now, CancellationToken cancellationToken) =>
        (from assignment in context.UserRoles.AsNoTracking()
         join role in context.Roles on assignment.RoleId equals role.Id
         where assignment.IsActive && (assignment.ExpiresOn == null || assignment.ExpiresOn > now) && assignment.BranchId != null && branchIds.Contains(assignment.BranchId.Value)
         orderby role.Name
         select new BranchAccess(assignment.UserId, assignment.BranchId!.Value, role.Code, role.Name)).ToListAsync(cancellationToken);

    private Task<List<BranchAccess>> ReadGrantedAsync(IReadOnlyCollection<Guid> branchIds, DateTimeOffset now, CancellationToken cancellationToken) =>
        context.UserTenantAccess.AsNoTracking()
            .Where(access => access.Status == TenantAccessStatus.Active && (access.ExpiresOn == null || access.ExpiresOn > now) && access.BranchId != null && branchIds.Contains(access.BranchId.Value))
            .Select(access => new BranchAccess(access.UserId, access.BranchId!.Value, BranchAccess.GrantedCode, BranchAccess.GrantedName))
            .ToListAsync(cancellationToken);
}
