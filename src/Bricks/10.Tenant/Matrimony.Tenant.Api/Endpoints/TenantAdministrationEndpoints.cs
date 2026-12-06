using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Tenant.Api.Endpoints;

public static class TenantAdministrationEndpoints
{
    public static RouteGroupBuilder MapTenantAdministrationEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/manage", (string? status, ClaimsPrincipal user, ITenantAdministrationService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), status, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(TenantPermissions.ViewPlatform));
        group.MapGet("/current", (ClaimsPrincipal user, ITenantAdministrationService service, CancellationToken cancellationToken) =>
            service.ReadCurrentAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        group.MapGet("/{id:guid}/details", (Guid id, ClaimsPrincipal user, ITenantAdministrationService service, CancellationToken cancellationToken) =>
            service.ReadDetailsAsync(user.ReadUserId(), id, cancellationToken).ToOkAsync());
        group.MapPut("/{id:guid}", (Guid id, UpdateTenantRequest request, ClaimsPrincipal user, ITenantAdministrationService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), id, request, cancellationToken).ToOkAsync());
        group.MapTenantRecordEndpoints();
        return group;
    }

    private static void MapTenantRecordEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}/history", (Guid id, ClaimsPrincipal user, ITenantAdministrationService service, CancellationToken cancellationToken) =>
            service.ListHistoryAsync(user.ReadUserId(), id, cancellationToken).ToOkAsync());
        group.MapGet("/{id:guid}/audit", (Guid id, ClaimsPrincipal user, ITenantAdministrationService service, CancellationToken cancellationToken) =>
            service.ListAuditAsync(user.ReadUserId(), id, cancellationToken).ToOkAsync());
        group.MapGet("/{id:guid}/provisioning", (Guid id, ClaimsPrincipal user, ITenantAdministrationService service, CancellationToken cancellationToken) =>
            service.ReadProvisioningAsync(user.ReadUserId(), id, cancellationToken).ToOkAsync());
    }
}
