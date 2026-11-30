using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/identity").WithTags("Identity");

        group.MapGet("/", async (IUserAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, IUserAccountService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        group.MapPost("/", async (IUserAccountService service, CancellationToken cancellationToken) =>
        {
            var response = await service.CreateAsync(cancellationToken);
            return Results.Created($"/api/identity/{response.Id}", response);
        });

        group.MapGet("/statistics", async (IUserAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints;
    }
}
