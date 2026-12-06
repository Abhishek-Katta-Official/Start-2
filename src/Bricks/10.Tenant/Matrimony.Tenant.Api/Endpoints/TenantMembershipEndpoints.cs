using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Tenant.Api.Endpoints;

public static class TenantMembershipEndpoints
{
    public static RouteGroupBuilder MapTenantMembershipEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}/users", (Guid id, ClaimsPrincipal user, ITenantMembershipService service, CancellationToken cancellationToken) =>
            service.ListUsersAsync(user.ReadUserId(), id, cancellationToken).ToOkAsync());
        group.MapGet("/{id:guid}/invitations", (Guid id, ClaimsPrincipal user, ITenantMembershipService service, CancellationToken cancellationToken) =>
            service.ListInvitationsAsync(user.ReadUserId(), id, cancellationToken).ToOkAsync());
        group.MapPost("/{id:guid}/invitations", (Guid id, InviteTenantUserRequest request, ClaimsPrincipal user, ITenantMembershipService service, CancellationToken cancellationToken) =>
            service.InviteAsync(user.ReadUserId(), id, request, cancellationToken).ToOkAsync());
        group.MapInvitationActionEndpoints();
        return group;
    }

    private static void MapInvitationActionEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/{id:guid}/invitations/{invitationId:guid}/resend", (Guid id, Guid invitationId, ClaimsPrincipal user, ITenantMembershipService service, CancellationToken cancellationToken) =>
            service.ResendAsync(user.ReadUserId(), id, invitationId, cancellationToken).ToOkAsync());
        group.MapPost("/{id:guid}/invitations/{invitationId:guid}/revoke", (Guid id, Guid invitationId, ClaimsPrincipal user, ITenantMembershipService service, CancellationToken cancellationToken) =>
            service.RevokeAsync(user.ReadUserId(), id, invitationId, cancellationToken).ToOkAsync());
        group.MapPost("/invitations/accept", (AcceptTenantInvitationRequest request, ClaimsPrincipal user, ITenantMembershipService service, CancellationToken cancellationToken) =>
            service.AcceptAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
    }
}
