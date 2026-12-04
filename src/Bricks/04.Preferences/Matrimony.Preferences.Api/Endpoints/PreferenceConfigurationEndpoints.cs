using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Preferences.Api.Endpoints;

public static class PreferenceConfigurationEndpoints
{
    public static void MapConfigurationEndpoints(this RouteGroupBuilder group)
    {
        var configuration = group.MapGroup("/configuration");
        configuration.MapGet("/fields", (Guid? tenantId, Guid? branchId, IPreferenceConfigurationService service, CancellationToken cancellationToken) =>
            service.ReadEffectiveAsync(tenantId, branchId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        configuration.MapGet("/sections", (IPreferenceConfigurationService service) => Results.Ok(service.ListSections())).RequireAuthorization(AuthorizationPolicies.SignedIn);
        configuration.MapGet("/{scope}", (string scope, Guid? scopeId, ClaimsPrincipal user, IPreferenceConfigurationService service, CancellationToken cancellationToken) =>
            service.ReadScopeAsync(scope, scopeId, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PreferencePermissions.ConfigView));
        configuration.MapPut("/{scope}", (string scope, Guid? scopeId, ReplacePreferenceFieldOverridesRequest request, ClaimsPrincipal user, IPreferenceConfigurationService service, CancellationToken cancellationToken) =>
            service.ReplaceScopeAsync(scope, scopeId, request, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PreferencePermissions.ConfigManage));
    }
}
