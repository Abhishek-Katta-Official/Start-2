using Matrimony.SharedKernel;
using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Branch.Api.Endpoints;

public static class BranchEndpoints
{
    public static IEndpointRouteBuilder MapBranchEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/branches").WithTags("Branch");

        group.MapGet("/", async (IBureauBranchService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListActiveAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, IBureauBranchService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        group.MapGet("/statistics", async (IBureauBranchService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken))).RequireAuthorization(AuthorizationPolicies.Staff);

        return endpoints;
    }
}
