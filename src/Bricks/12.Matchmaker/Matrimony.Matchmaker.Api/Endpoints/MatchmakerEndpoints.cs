using System.Security.Claims;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Matchmaker.Api.Endpoints;

public static class MatchmakerEndpoints
{
    public static IEndpointRouteBuilder MapMatchmakerEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/matchmakers").WithTags("Matchmaker");

        group.MapGet("/", async (Guid? branchId, IMatchmakerStaffService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListActiveAsync(branchId, cancellationToken)));

        group.MapGet("/me", async (ClaimsPrincipal user, IMatchmakerStaffService service, CancellationToken cancellationToken) =>
            await service.FindByUserAsync(user.ReadUserId(), cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound())
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/{id:guid}", async (Guid id, IMatchmakerStaffService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        group.MapGet("/statistics", async (IMatchmakerStaffService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken))).RequireAuthorization(AuthorizationPolicies.Staff);

        return endpoints;
    }
}
