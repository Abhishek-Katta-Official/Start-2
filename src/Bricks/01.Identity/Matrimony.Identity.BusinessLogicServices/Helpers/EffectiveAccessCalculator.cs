using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class EffectiveAccessCalculator
{
    public static IReadOnlyList<EffectiveGrant> ExpandRoles(IReadOnlyList<UserRoleAssignment> assignments, IReadOnlyDictionary<Guid, AccessRole> roles, IReadOnlyList<RolePermission> rolePermissions, IReadOnlyDictionary<Guid, AccessPermission> permissions) =>
        assignments
            .SelectMany(assignment => rolePermissions
                .Where(rolePermission => rolePermission.RoleId == assignment.RoleId && permissions.ContainsKey(rolePermission.PermissionId))
                .Select(rolePermission => new EffectiveGrant(permissions[rolePermission.PermissionId].Code, $"Role: {roles[assignment.RoleId].Name}", assignment.ScopeType.ToString(), assignment.TenantId, assignment.BranchId)))
            .ToList();

    public static EffectiveAccess Combine(IReadOnlyList<EffectiveGrant> roleGrants, IReadOnlyList<UserPermissionOverride> overrides, IReadOnlyList<AccessPermission> permissions)
    {
        var codes = permissions.ToDictionary(permission => permission.Id, permission => permission.Code);
        var denied = overrides.Where(item => item.Effect == PermissionEffect.Deny && codes.ContainsKey(item.PermissionId)).Select(item => codes[item.PermissionId]).ToHashSet();
        var allowed = overrides.Where(item => item.Effect == PermissionEffect.Allow && codes.ContainsKey(item.PermissionId))
            .Select(item => new EffectiveGrant(codes[item.PermissionId], "Override: allow", item.ScopeType.ToString(), item.TenantId, item.BranchId));
        var grants = roleGrants.Concat(allowed).Where(grant => !denied.Contains(grant.PermissionCode)).ToList();
        return new EffectiveAccess(grants.Select(grant => grant.PermissionCode).ToHashSet(), grants, denied);
    }
}
