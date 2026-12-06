using Matrimony.SharedKernel;
using Matrimony.Endpoints;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Matching.Api.Endpoints;

public static class MatchCandidateEndpoints
{
    public static void MapCandidateEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", (IMatchCandidateService service, CancellationToken cancellationToken) =>
            service.ListAsync(cancellationToken).ToOkAsync());
        group.MapGet("/{id:guid}", (Guid id, IMatchCandidateService service, CancellationToken cancellationToken) =>
            service.FindAsync(id, cancellationToken).ToOkOrNotFoundAsync());
        group.MapPost("/", async (IMatchCandidateService service, CancellationToken cancellationToken) =>
        {
            var response = await service.CreateAsync(cancellationToken);
            return Results.Created($"/api/matching/{response.Id}", response);
        });
        group.MapGet("/statistics", (IMatchCandidateService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
    }
}
