using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Matching.Api.Endpoints;

public static class OverrideEndpoints
{
    public static void MapOverrideEndpoints(this RouteGroupBuilder group)
    {
        var overrides = group.MapGroup("/overrides").RequireAuthorization(AuthorizationPolicies.Staff);
        overrides.MapGet("/", (Guid memberUserId, IMatchOverrideService service, CancellationToken cancellationToken) =>
            service.ListForMemberAsync(memberUserId, cancellationToken).ToOkAsync());
        overrides.MapPost("/", (MatchOverrideRequest request, ClaimsPrincipal user, IMatchOverrideService service, CancellationToken cancellationToken) =>
            service.AddAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        overrides.MapDelete("/{id:guid}", (Guid id, IMatchOverrideService service, CancellationToken cancellationToken) =>
            service.RemoveAsync(id, cancellationToken).ToNoContentAsync());
    }
}
