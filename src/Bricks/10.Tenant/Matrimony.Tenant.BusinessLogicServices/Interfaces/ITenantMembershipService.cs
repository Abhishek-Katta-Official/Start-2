using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Interfaces;

public interface ITenantMembershipService
{
    Task<IReadOnlyList<TenantUserResponse>> ListUsersAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TenantInvitationResponse>> ListInvitationsAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken);

    Task<TenantInvitationResponse> InviteAsync(Guid actorUserId, Guid tenantId, InviteTenantUserRequest request, CancellationToken cancellationToken);

    Task<TenantInvitationResponse> ResendAsync(Guid actorUserId, Guid tenantId, Guid invitationId, CancellationToken cancellationToken);

    Task<TenantInvitationResponse> RevokeAsync(Guid actorUserId, Guid tenantId, Guid invitationId, CancellationToken cancellationToken);

    Task<TenantInvitationResponse> AcceptAsync(Guid userId, AcceptTenantInvitationRequest request, CancellationToken cancellationToken);
}
