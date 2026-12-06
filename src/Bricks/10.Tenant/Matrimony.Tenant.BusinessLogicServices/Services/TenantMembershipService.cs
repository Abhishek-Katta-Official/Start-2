using Matrimony.Tenant.BusinessLogicServices.Helpers;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.BusinessLogicServices.Mappers;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class TenantMembershipService(
    IBureauTenantRepository tenants,
    ITenantMembershipRepository members,
    TenantAccessGuard guard,
    InvitationWorkflow workflow,
    InvitationAcceptor acceptor,
    TimeProvider timeProvider) : ITenantMembershipService
{
    public async Task<IReadOnlyList<TenantUserResponse>> ListUsersAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken)
    {
        await guard.EnsureTenantAsync(actorUserId, tenantId, TenantPermissions.UserView, cancellationToken);
        return (await members.ListUsersAsync(tenantId, cancellationToken)).Select(user => user.MapToResponse()).ToList();
    }

    public async Task<IReadOnlyList<TenantInvitationResponse>> ListInvitationsAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken)
    {
        await guard.EnsureTenantAsync(actorUserId, tenantId, TenantPermissions.UserView, cancellationToken);
        var now = timeProvider.GetUtcNow();
        return (await members.ListInvitationsAsync(tenantId, cancellationToken)).Select(invitation => invitation.MapToResponse(now)).ToList();
    }

    public async Task<TenantInvitationResponse> InviteAsync(Guid actorUserId, Guid tenantId, InviteTenantUserRequest request, CancellationToken cancellationToken)
    {
        await guard.EnsureTenantAsync(actorUserId, tenantId, TenantPermissions.UserInvite, cancellationToken);
        var tenant = await tenants.RequireAsync(tenantId, cancellationToken);
        var invitation = await workflow.InviteAsync(tenant, request.Email, actorUserId, cancellationToken);
        return invitation.MapToResponse(timeProvider.GetUtcNow());
    }

    public async Task<TenantInvitationResponse> ResendAsync(Guid actorUserId, Guid tenantId, Guid invitationId, CancellationToken cancellationToken)
    {
        await guard.EnsureTenantAsync(actorUserId, tenantId, TenantPermissions.UserInvite, cancellationToken);
        var tenant = await tenants.RequireAsync(tenantId, cancellationToken);
        var invitation = await workflow.ResendAsync(tenant, invitationId, actorUserId, cancellationToken);
        return invitation.MapToResponse(timeProvider.GetUtcNow());
    }

    public async Task<TenantInvitationResponse> RevokeAsync(Guid actorUserId, Guid tenantId, Guid invitationId, CancellationToken cancellationToken)
    {
        await guard.EnsureTenantAsync(actorUserId, tenantId, TenantPermissions.UserManage, cancellationToken);
        var tenant = await tenants.RequireAsync(tenantId, cancellationToken);
        var invitation = await workflow.RevokeAsync(tenant, invitationId, actorUserId, cancellationToken);
        return invitation.MapToResponse(timeProvider.GetUtcNow());
    }

    public async Task<TenantInvitationResponse> AcceptAsync(Guid userId, AcceptTenantInvitationRequest request, CancellationToken cancellationToken) =>
        (await acceptor.AcceptAsync(userId, request.Token, cancellationToken)).MapToResponse(timeProvider.GetUtcNow());
}
