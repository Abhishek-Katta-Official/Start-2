using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Shortlist.Api.Endpoints;

public static class ShortlistSettingsEndpoints
{
    public static void MapShortlistSettingsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/settings", (IShortlistSettingsService service, CancellationToken cancellationToken) =>
            service.ReadAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPut("/settings", (ShortlistSettingsRequest request, IShortlistSettingsService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.PlatformAdmin);
        group.MapGet("/statistics", (IShortlistService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
    }
}
