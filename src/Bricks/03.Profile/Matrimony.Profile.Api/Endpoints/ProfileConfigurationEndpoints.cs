using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileConfigurationEndpoints
{
    public static void MapConfigurationEndpoints(this RouteGroupBuilder group)
    {
        var configuration = group.MapGroup("/configuration");
        configuration.MapGet("/fields", (Guid? tenantId, Guid? branchId, IProfileConfigurationService service, CancellationToken cancellationToken) =>
            service.ListEffectiveAsync(tenantId, branchId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        configuration.MapGet("/{scope}", (string scope, Guid? scopeId, ClaimsPrincipal user, IProfileConfigurationService service, CancellationToken cancellationToken) =>
            service.ReadScopeAsync(scope, scopeId, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(ProfilePermissions.ConfigView));
        configuration.MapPut("/{scope}", (string scope, Guid? scopeId, ReplaceFieldOverridesRequest request, ClaimsPrincipal user, IProfileConfigurationService service, CancellationToken cancellationToken) =>
            service.ReplaceScopeAsync(scope, scopeId, request, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(ProfilePermissions.ConfigManage));
    }
}
