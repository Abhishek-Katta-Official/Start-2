using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Member.Api.Endpoints;

public static class MemberUserEndpoints
{
    public static void MapMemberUserEndpoints(this RouteGroupBuilder group)
    {
        var users = group.MapGroup("/{memberId:guid}/users").RequireAuthorization(AuthorizationPolicies.SignedIn);
        users.MapGet("/", (Guid memberId, ClaimsPrincipal user, IMemberUserService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        users.MapPost("/", (Guid memberId, LinkUserRequest request, ClaimsPrincipal user, IMemberUserService service, CancellationToken cancellationToken) =>
            service.LinkAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        users.MapPatch("/{linkId:guid}", (Guid memberId, Guid linkId, UpdateLinkRequest request, ClaimsPrincipal user, IMemberUserService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), memberId, linkId, request, cancellationToken).ToOkAsync());
        users.MapDelete("/{linkId:guid}", (Guid memberId, Guid linkId, string? reason, ClaimsPrincipal user, IMemberUserService service, CancellationToken cancellationToken) =>
            service.RevokeAsync(user.ReadUserId(), memberId, linkId, reason, cancellationToken).ToOkAsync());
        group.MapGrantEndpoints(users);
    }

    private static void MapGrantEndpoints(this RouteGroupBuilder group, RouteGroupBuilder users)
    {
        users.MapPost("/{linkId:guid}/resend-invitation", (Guid memberId, Guid linkId, ClaimsPrincipal user, IMemberUserService service, CancellationToken cancellationToken) =>
            service.ResendInvitationAsync(user.ReadUserId(), memberId, linkId, cancellationToken).ToOkAsync());
        var grants = group.MapGroup("/{memberId:guid}/access-grants").RequireAuthorization(AuthorizationPolicies.SignedIn);
        grants.MapGet("/", (Guid memberId, ClaimsPrincipal user, IMemberUserService service, CancellationToken cancellationToken) =>
            service.ListGrantsAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        grants.MapPost("/", (Guid memberId, GrantAccessRequest request, ClaimsPrincipal user, IMemberUserService service, CancellationToken cancellationToken) =>
            service.GrantAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        grants.MapDelete("/{grantId:guid}", (Guid memberId, Guid grantId, ClaimsPrincipal user, IMemberUserService service, CancellationToken cancellationToken) =>
            service.RevokeGrantAsync(user.ReadUserId(), memberId, grantId, cancellationToken).ToOkAsync());
    }
}
