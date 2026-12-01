using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class RoleService(IAccessControlRepository access, RolePermissionWriter permissionWriter, RoleCatalogueReader reader) : IRoleService
{
    public Task<IReadOnlyList<RoleResponse>> ListAsync(CancellationToken cancellationToken) => reader.ListAsync(cancellationToken);

    public async Task<IReadOnlyList<PermissionResponse>> ListPermissionsAsync(CancellationToken cancellationToken) =>
        (await access.ListPermissionsAsync(cancellationToken)).Select(permission => permission.MapToResponse()).ToList();

    public async Task<RoleResponse> CreateAsync(SaveRoleRequest request, CancellationToken cancellationToken)
    {
        var code = RoleRules.NormalizeCode(request.Code);
        if ((await access.ListRolesAsync(cancellationToken)).Any(role => role.Code == code)) throw new BusinessRuleException("identity.role_exists", $"A role with the code {code} already exists.");
        var role = access.Add(AccessRole.Create(code, request.Name, request.Description, EnumReader.Read<RoleScope>(request.ScopeType, "Scope")));
        await access.SaveChangesAsync(cancellationToken);
        return role.MapToResponse([]);
    }

    public async Task<RoleResponse> UpdateAsync(Guid roleId, SaveRoleRequest request, CancellationToken cancellationToken)
    {
        var role = await reader.RequireAsync(roleId, cancellationToken);
        role.Update(request.Name, request.Description, request.IsActive || role.IsSystemRole);
        await access.SaveChangesAsync(cancellationToken);
        return await reader.ReadAsync(role, cancellationToken);
    }

    public async Task<RoleResponse> SetPermissionsAsync(Guid roleId, Guid actorUserId, SetRolePermissionsRequest request, CancellationToken cancellationToken)
    {
        var role = await reader.RequireAsync(roleId, cancellationToken);
        await permissionWriter.ReplaceAsync(role, request.PermissionCodes, actorUserId, cancellationToken);
        await access.SaveChangesAsync(cancellationToken);
        return await reader.ReadAsync(role, cancellationToken);
    }
}
