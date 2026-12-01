using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Matching.Api.Endpoints;

public static class RecommendationEndpoints
{
    public static void MapRecommendationEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/recommendations", (ClaimsPrincipal user, IMatchRecommendationService service, CancellationToken cancellationToken) =>
            service.ListTodayAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/recommendations/{candidateUserId:guid}/dismiss", (Guid candidateUserId, ClaimsPrincipal user, IMatchRecommendationService service, CancellationToken cancellationToken) =>
            service.DismissAsync(user.ReadUserId(), candidateUserId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapGet("/members/{memberUserId:guid}/recommendations", (Guid memberUserId, IMatchRecommendationService service, CancellationToken cancellationToken) =>
            service.ListTodayAsync(memberUserId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapPost("/recalculate", (IMatchRecalculationService service, CancellationToken cancellationToken) =>
            service.RecalculateAllAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.PlatformAdmin);
    }
}
