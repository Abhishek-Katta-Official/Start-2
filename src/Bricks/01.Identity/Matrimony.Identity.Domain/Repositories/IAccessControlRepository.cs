using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Values;

namespace Matrimony.Identity.Domain.Repositories;

public interface IAccessControlRepository
{
    AccessRole Add(AccessRole role);

    void Add(RolePermission rolePermission);

    void Remove(IEnumerable<RolePermission> rolePermissions);

    UserRoleAssignment Add(UserRoleAssignment assignment);

    UserPermissionOverride Add(UserPermissionOverride permissionOverride);

    UserTenantAccess Add(UserTenantAccess access);

    Task<IReadOnlyList<AccessRole>> ListRolesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<AccessPermission>> ListPermissionsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<RolePermission>> ListRolePermissionsAsync(IReadOnlyCollection<Guid> roleIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserRoleAssignment>> ListAssignmentsAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserPermissionOverride>> ListOverridesAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserTenantAccess>> ListTenantAccessAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListUserIdsWithRolesAsync(IReadOnlyCollection<Guid> roleIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<BranchAccess>> ListBranchAccessAsync(IReadOnlyCollection<Guid> branchIds, DateTimeOffset now, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
