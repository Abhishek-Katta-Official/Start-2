namespace Matrimony.Identity.Models.ValueObjects;

public sealed record EffectiveAccess(IReadOnlySet<string> PermissionCodes, IReadOnlyList<EffectiveGrant> Grants, IReadOnlySet<string> DeniedCodes)
{
    public bool Allows(string permissionCode) => PermissionCodes.Contains(permissionCode);

    public bool AllowsOnPlatform(string permissionCode) =>
        Grants.Any(grant => grant.PermissionCode == permissionCode && grant.ScopeType == "Platform") && !DeniedCodes.Contains(permissionCode);
}
