using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Tenant.Api.Endpoints;

public static class TenantEndpoints
{
    public static IEndpointRouteBuilder MapTenantEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/tenants").WithTags("Tenant");

        group.MapGet("/", async (IBureauTenantService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListActiveAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, IBureauTenantService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        group.MapGet("/statistics", async (IBureauTenantService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken))).RequireAuthorization(AuthorizationPolicies.Staff);

        return endpoints;
    }
}
