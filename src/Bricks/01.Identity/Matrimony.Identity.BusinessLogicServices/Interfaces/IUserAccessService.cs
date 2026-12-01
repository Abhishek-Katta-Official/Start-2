using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IUserAccessService
{
    Task<UserDetailsResponse> AssignRoleAsync(Guid userId, Guid actorUserId, AssignRoleRequest request, CancellationToken cancellationToken);

    Task<UserDetailsResponse> RevokeRoleAsync(Guid userId, Guid assignmentId, Guid actorUserId, CancellationToken cancellationToken);

    Task<UserDetailsResponse> AddOverrideAsync(Guid userId, Guid actorUserId, PermissionOverrideRequest request, CancellationToken cancellationToken);

    Task<UserDetailsResponse> RevokeOverrideAsync(Guid userId, Guid overrideId, Guid actorUserId, CancellationToken cancellationToken);

    Task<UserDetailsResponse> GrantTenantAccessAsync(Guid userId, Guid actorUserId, TenantAccessRequest request, CancellationToken cancellationToken);

    Task<UserDetailsResponse> RevokeTenantAccessAsync(Guid userId, Guid accessId, Guid actorUserId, CancellationToken cancellationToken);

    Task<EffectivePermissionsResponse> ReadEffectiveAsync(Guid userId, CancellationToken cancellationToken);
}
