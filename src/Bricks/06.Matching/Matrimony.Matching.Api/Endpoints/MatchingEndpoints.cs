using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Matching.Api.Endpoints;

public static class MatchingEndpoints
{
    public static IEndpointRouteBuilder MapMatchingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/matching").WithTags("Matching");

        group.MapGet("/", async (IMatchCandidateService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, IMatchCandidateService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        group.MapPost("/", async (IMatchCandidateService service, CancellationToken cancellationToken) =>
        {
            var response = await service.CreateAsync(cancellationToken);
            return Results.Created($"/api/matching/{response.Id}", response);
        });

        group.MapGet("/statistics", async (IMatchCandidateService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints;
    }
}
