using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class RoleCatalogueReader(IAccessControlRepository access)
{
    public async Task<IReadOnlyList<RoleResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var roles = await access.ListRolesAsync(cancellationToken);
        var codes = await ReadCodesAsync(roles.Select(role => role.Id).ToList(), cancellationToken);
        return roles.Select(role => role.MapToResponse(codes.Where(item => item.RoleId == role.Id).Select(item => item.Code))).ToList();
    }

    public async Task<RoleResponse> ReadAsync(AccessRole role, CancellationToken cancellationToken) =>
        role.MapToResponse((await ReadCodesAsync([role.Id], cancellationToken)).Select(item => item.Code));

    public async Task<AccessRole> RequireAsync(Guid roleId, CancellationToken cancellationToken) =>
        (await access.ListRolesAsync(cancellationToken)).FirstOrDefault(role => role.Id == roleId) ?? throw IdentityErrors.NotFound("role");

    private async Task<IReadOnlyList<(Guid RoleId, string Code)>> ReadCodesAsync(IReadOnlyCollection<Guid> roleIds, CancellationToken cancellationToken)
    {
        var permissions = (await access.ListPermissionsAsync(cancellationToken)).ToDictionary(permission => permission.Id, permission => permission.Code);
        return (await access.ListRolePermissionsAsync(roleIds, cancellationToken)).Where(item => permissions.ContainsKey(item.PermissionId)).Select(item => (item.RoleId, permissions[item.PermissionId])).ToList();
    }
}
