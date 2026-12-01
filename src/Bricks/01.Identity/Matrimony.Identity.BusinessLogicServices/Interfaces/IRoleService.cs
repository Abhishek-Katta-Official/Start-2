using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IRoleService
{
    Task<IReadOnlyList<RoleResponse>> ListAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PermissionResponse>> ListPermissionsAsync(CancellationToken cancellationToken);

    Task<RoleResponse> CreateAsync(SaveRoleRequest request, CancellationToken cancellationToken);

    Task<RoleResponse> UpdateAsync(Guid roleId, SaveRoleRequest request, CancellationToken cancellationToken);

    Task<RoleResponse> SetPermissionsAsync(Guid roleId, Guid actorUserId, SetRolePermissionsRequest request, CancellationToken cancellationToken);
}
