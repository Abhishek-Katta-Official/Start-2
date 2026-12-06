using Matrimony.SharedKernel;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.PrivacySafety.Api.Endpoints;

public static class PrivacySafetyEndpoints
{
    public static IEndpointRouteBuilder MapPrivacySafetyEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/privacy-safety").WithTags("PrivacySafety").RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/", async (IAbuseReportService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, IAbuseReportService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        group.MapPost("/", async (IAbuseReportService service, CancellationToken cancellationToken) =>
        {
            var response = await service.CreateAsync(cancellationToken);
            return Results.Created($"/api/privacy-safety/{response.Id}", response);
        });

        group.MapGet("/statistics", async (IAbuseReportService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints.MapBlockEndpoints();
    }
}
