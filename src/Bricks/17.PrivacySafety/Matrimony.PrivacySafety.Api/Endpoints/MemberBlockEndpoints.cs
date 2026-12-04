using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.PrivacySafety.Api.Endpoints;

public static class MemberBlockEndpoints
{
    public static IEndpointRouteBuilder MapBlockEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var blocks = endpoints.MapGroup("/api/privacy-safety/blocks").WithTags("PrivacySafety").RequireAuthorization(AuthorizationPolicies.SignedIn);
        blocks.MapGet("/", (ClaimsPrincipal user, IMemberBlockService service, CancellationToken cancellationToken) => service.ListAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        blocks.MapPost("/", (ClaimsPrincipal user, BlockMemberRequest request, IMemberBlockService service, CancellationToken cancellationToken) => service.BlockAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        blocks.MapDelete("/{blockedUserId:guid}", async (ClaimsPrincipal user, Guid blockedUserId, IMemberBlockService service, CancellationToken cancellationToken) =>
            await service.UnblockAsync(user.ReadUserId(), blockedUserId, cancellationToken) ? Results.NoContent() : Results.NotFound());
        return endpoints;
    }
}
