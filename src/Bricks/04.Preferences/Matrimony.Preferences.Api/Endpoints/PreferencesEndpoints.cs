using System.Security.Claims;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Preferences.Api.Endpoints;

public static class PreferencesEndpoints
{
    public static IEndpointRouteBuilder MapPreferencesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/preferences").WithTags("Preferences");
        group.MapGet("/me", (ClaimsPrincipal user, IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            service.FindMineAsync(user.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPut("/me", (PartnerPreferenceRequest request, ClaimsPrincipal user, IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            service.SaveMineAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapGet("/", (IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            service.ListAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/statistics", (IPartnerPreferenceService service, CancellationToken cancellationToken) => service.CalculateStatisticsAsync(cancellationToken).ToOkAsync());
        return endpoints;
    }
}
