using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.PrivacySafety.Api.Endpoints;

public static class MemberBlockEndpoints
{
    public static RouteGroupBuilder MapBlockEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/blocks", (ClaimsPrincipal user, IMemberBlockService service, CancellationToken cancellationToken) => service.ListAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        group.MapPost("/blocks", (ClaimsPrincipal user, BlockMemberRequest request, IMemberBlockService service, CancellationToken cancellationToken) =>
            service.BlockAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        group.MapDelete("/blocks/{blockedUserId:guid}", async (ClaimsPrincipal user, Guid blockedUserId, IMemberBlockService service, CancellationToken cancellationToken) =>
            await service.UnblockAsync(user.ReadUserId(), blockedUserId, cancellationToken) ? Results.NoContent() : Results.NotFound());
        group.MapPost("/admin/blocks/revoke", async (RevokeBlockRequest request, ClaimsPrincipal user, IMemberBlockService service, CancellationToken cancellationToken) =>
            await service.RevokeAsStaffAsync(user.ReadUserId(), request, cancellationToken) ? Results.NoContent() : Results.NotFound()).RequireAuthorization(AuthorizationPolicies.Permission(PrivacySafetyPermissions.BlockRevoke));
        return group;
    }
}
