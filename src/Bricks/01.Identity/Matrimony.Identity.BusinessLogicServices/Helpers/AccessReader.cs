using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class AccessReader(IAccessControlRepository access, TimeProvider timeProvider)
{
    public async Task<(IReadOnlyList<RoleAssignmentResponse> Roles, IReadOnlyList<PermissionOverrideResponse> Overrides, IReadOnlyList<TenantAccessResponse> TenantAccess)> ReadAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = (await access.ListRolesAsync(cancellationToken)).ToDictionary(role => role.Id);
        var permissions = (await access.ListPermissionsAsync(cancellationToken)).ToDictionary(permission => permission.Id, permission => permission.Code);
        var assignments = (await access.ListAssignmentsAsync(userId, cancellationToken)).Select(item => item.MapToResponse(roles.GetValueOrDefault(item.RoleId), timeProvider.GetUtcNow())).ToList();
        var overrides = (await access.ListOverridesAsync(userId, cancellationToken)).Select(item => item.MapToResponse(permissions.GetValueOrDefault(item.PermissionId, "?"))).ToList();
        return (assignments, overrides, (await access.ListTenantAccessAsync(userId, cancellationToken)).Select(item => item.MapToResponse()).ToList());
    }
}
