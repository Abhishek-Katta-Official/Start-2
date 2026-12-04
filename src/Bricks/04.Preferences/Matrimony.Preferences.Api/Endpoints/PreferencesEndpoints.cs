using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Preferences.Api.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Preferences.Api.Endpoints;

public static class PreferencesEndpoints
{
    public static IEndpointRouteBuilder MapPreferencesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/preferences").WithTags("Preferences");
        group.MapWorkspaces();
        group.MapStaffEndpoints();
        group.MapConfigurationEndpoints();
        group.MapTemplateEndpoints();
        return endpoints;
    }

    private static void MapWorkspaces(this RouteGroupBuilder group)
    {
        group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn).MapWorkspaceEndpoints(PreferenceTargets.Mine);
        group.MapGroup($"/members/{{{PreferenceTargets.MemberRouteValue}:guid}}").RequireAuthorization(AuthorizationPolicies.PermissionOrMemberAccess(PreferencePermissions.View, MemberAccessArea.Profile)).MapWorkspaceEndpoints(PreferenceTargets.Member);
    }

    private static void MapStaffEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", (ClaimsPrincipal user, IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PreferencePermissions.View));
        group.MapGet("/statistics", (IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/shared/{ownerUserId:guid}", (Guid ownerUserId, IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            service.FindSharedAsync(ownerUserId, cancellationToken).ToOkOrNotFoundAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
    }
}
