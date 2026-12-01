using Matrimony.Endpoints;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Matching.Api.Endpoints;

public static class ScoringSettingsEndpoints
{
    public static void MapScoringSettingsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/weights", (IMatchScoringSettingsService service, CancellationToken cancellationToken) =>
            service.ReadAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapPut("/weights", (MatchScoringSettingsRequest request, IMatchScoringSettingsService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.PlatformAdmin);
    }
}
