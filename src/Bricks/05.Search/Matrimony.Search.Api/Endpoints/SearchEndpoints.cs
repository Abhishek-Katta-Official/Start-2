using Matrimony.Search.Api.Helpers;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Search.Api.Endpoints;

public static class SearchEndpoints
{
    public static IEndpointRouteBuilder MapSearchEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/search").WithTags("Search");
        group.MapMemberWorkspaces();
        group.MapGroup("/staff").RequireAuthorization(AuthorizationPolicies.Permission(SearchPermissions.TenantExecute)).MapSearchExecutionEndpoints(SearchTargets.Staff);
        group.MapSearchConfigurationEndpoints();
        group.MapSearchIndexEndpoints();
        return endpoints;
    }

    private static void MapMemberWorkspaces(this RouteGroupBuilder group)
    {
        var mine = group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn);
        var member = group.MapGroup($"/members/{{{SearchTargets.MemberRouteValue}:guid}}").RequireAuthorization(AuthorizationPolicies.PermissionOrMemberAccess(SearchPermissions.MatchmakerExecute, MemberAccessArea.Profile));
        foreach (var (workspace, target) in new[] { (mine, SearchTargets.Mine), (member, SearchTargets.Member) })
        {
            workspace.MapSearchExecutionEndpoints(target);
            workspace.MapSavedSearchEndpoints(target);
            workspace.MapHistoryEndpoints(target);
        }
    }
}
