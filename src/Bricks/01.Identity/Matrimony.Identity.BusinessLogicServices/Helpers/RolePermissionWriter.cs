using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class RolePermissionWriter(IAccessControlRepository access, TimeProvider timeProvider)
{
    public async Task ReplaceAsync(AccessRole role, IReadOnlyList<string> permissionCodes, Guid actorUserId, CancellationToken cancellationToken)
    {
        EnsureEditable(role);
        var wanted = await ResolvePermissionIdsAsync(permissionCodes, cancellationToken);
        var current = await access.ListRolePermissionsAsync([role.Id], cancellationToken);
        access.Remove(current.Where(item => !wanted.Contains(item.PermissionId)));
        foreach (var permissionId in wanted.Except(current.Select(item => item.PermissionId))) access.Add(RolePermission.Grant(role.Id, permissionId, actorUserId, timeProvider.GetUtcNow()));
    }

    private static void EnsureEditable(AccessRole role)
    {
        if (role.Code == RoleCatalogue.PlatformSuperAdmin)
        {
            throw new BusinessRuleException("identity.role_protected", "The platform super admin role always keeps every permission.");
        }
    }

    private async Task<HashSet<Guid>> ResolvePermissionIdsAsync(IReadOnlyList<string> permissionCodes, CancellationToken cancellationToken)
    {
        var permissions = (await access.ListPermissionsAsync(cancellationToken)).ToDictionary(permission => permission.Code, permission => permission.Id);
        var unknown = permissionCodes.Where(code => !permissions.ContainsKey(code)).ToList();
        return unknown.Count == 0 ? permissionCodes.Select(code => permissions[code]).ToHashSet() : throw new BusinessRuleException("identity.permission_unknown", "Some permissions don't exist.", unknown);
    }
}
