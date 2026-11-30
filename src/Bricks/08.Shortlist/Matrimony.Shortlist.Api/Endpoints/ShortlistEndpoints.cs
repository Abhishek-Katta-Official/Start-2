using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Shortlist.Api.Endpoints;

public static class ShortlistEndpoints
{
    public static IEndpointRouteBuilder MapShortlistEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/shortlists").WithTags("Shortlist");

        group.MapGet("/", async (IShortlistEntryService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, IShortlistEntryService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        group.MapPost("/", async (IShortlistEntryService service, CancellationToken cancellationToken) =>
        {
            var response = await service.CreateAsync(cancellationToken);
            return Results.Created($"/api/shortlists/{response.Id}", response);
        });

        group.MapGet("/statistics", async (IShortlistEntryService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints;
    }
}
