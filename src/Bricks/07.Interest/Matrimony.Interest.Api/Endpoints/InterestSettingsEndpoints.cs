using Matrimony.Endpoints;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Interest.Api.Endpoints;

public static class InterestSettingsEndpoints
{
    public static void MapInterestSettingsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/settings", (IEngagementSettingsService service, CancellationToken cancellationToken) =>
            service.ReadAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPut("/settings", (EngagementSettingsRequest request, IEngagementSettingsService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.PlatformAdmin);
        group.MapGet("/statistics", (IInterestService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync());
    }
}
