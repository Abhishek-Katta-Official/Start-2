using Matrimony.Endpoints;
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
        var group = endpoints.MapGroup("/api/tenants").WithTags("Tenant").RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapGet("/", (IBureauTenantService service, CancellationToken cancellationToken) =>
            service.ListActiveAsync(cancellationToken).ToOkAsync());
        group.MapGet("/{id:guid}", (Guid id, IBureauTenantService service, CancellationToken cancellationToken) =>
            service.FindAsync(id, cancellationToken).ToOkOrNotFoundAsync());
        group.MapGet("/statistics", (IBureauTenantService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapTenantAdministrationEndpoints().MapTenantLifecycleEndpoints().MapTenantMembershipEndpoints();
        return endpoints;
    }
}
