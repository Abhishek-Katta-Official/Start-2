using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Tenant.Api.Endpoints;

public static class TenantLifecycleEndpoints
{
    private static readonly (string Route, TenantLifecycleAction Action)[] Actions =
    [
        ("activate", TenantLifecycleAction.Activate),
        ("suspend", TenantLifecycleAction.Suspend),
        ("reactivate", TenantLifecycleAction.Reactivate),
        ("close", TenantLifecycleAction.RequestClosure),
        ("closure/complete", TenantLifecycleAction.CompleteClosure),
    ];

    public static RouteGroupBuilder MapTenantLifecycleEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/", (CreateTenantRequest request, ClaimsPrincipal user, ITenantProvisioningService service, CancellationToken cancellationToken) =>
            service.CreateAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(TenantPermissions.Create));
        group.MapPost("/{id:guid}/provisioning/resume", (Guid id, ClaimsPrincipal user, ITenantProvisioningService service, CancellationToken cancellationToken) =>
            service.ResumeAsync(user.ReadUserId(), id, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(TenantPermissions.Create));
        foreach (var (route, action) in Actions)
        {
            group.MapPost($"/{{id:guid}}/{route}", (Guid id, TenantLifecycleRequest request, ClaimsPrincipal user, ITenantLifecycleService service, CancellationToken cancellationToken) =>
                service.ChangeStatusAsync(user.ReadUserId(), id, action, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(TenantPermissions.ForAction(action)));
        }
        return group;
    }
}
