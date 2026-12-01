using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Models.ValueObjects;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class EffectiveAccessResolver(IAccessControlRepository access, TimeProvider timeProvider) : IPermissionReader
{
    private readonly Dictionary<Guid, EffectiveAccess> _cache = [];

    public async Task<bool> HasPermissionAsync(Guid userId, string permissionCode, CancellationToken cancellationToken) =>
        (await ResolveAsync(userId, cancellationToken)).Allows(permissionCode);

    public async Task<EffectiveAccess> ResolveAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(userId, out var cached)) return cached;
        var now = timeProvider.GetUtcNow();
        var grants = await ListRoleGrantsAsync(userId, now, cancellationToken);
        var overrides = (await access.ListOverridesAsync(userId, cancellationToken)).Where(item => item.IsEffective(now)).ToList();
        return _cache[userId] = EffectiveAccessCalculator.Combine(grants, overrides, await access.ListPermissionsAsync(cancellationToken));
    }

    private async Task<IReadOnlyList<EffectiveGrant>> ListRoleGrantsAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var assignments = (await access.ListAssignmentsAsync(userId, cancellationToken)).Where(item => item.IsEffective(now)).ToList();
        var roles = (await access.ListRolesAsync(cancellationToken)).Where(role => role.IsActive).ToDictionary(role => role.Id);
        var rolePermissions = await access.ListRolePermissionsAsync(assignments.Select(item => item.RoleId).ToList(), cancellationToken);
        var permissions = (await access.ListPermissionsAsync(cancellationToken)).Where(permission => permission.IsActive).ToDictionary(permission => permission.Id);
        return EffectiveAccessCalculator.ExpandRoles(assignments.Where(item => roles.ContainsKey(item.RoleId)).ToList(), roles, rolePermissions, permissions);
    }
}
