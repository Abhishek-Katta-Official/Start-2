using System.Security.Claims;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.DTOs.Requests;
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

        group.MapGet("/me", async (ClaimsPrincipal user, IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            await service.FindMineAsync(user.ReadUserId(), cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound())
            .RequireAuthorization(AuthorizationPolicies.SignedIn);

        group.MapPut("/me", async (PartnerPreferenceRequest request, ClaimsPrincipal user, IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SaveMineAsync(user.ReadUserId(), request, cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.SignedIn);

        group.MapGet("/", async (IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/statistics", async (IPartnerPreferenceService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints;
    }
}
