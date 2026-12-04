using Matrimony.Interest.Api.Helpers;
using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Interest.Api.Endpoints;

public static class InterestEndpoints
{
    public static IEndpointRouteBuilder MapInterestEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/interests").WithTags("Interest");
        group.MapAdministrationEndpoints();
        group.MapGroup($"/members/{{{InterestTargets.MemberRouteValue}:guid}}").RequireAuthorization(AuthorizationPolicies.PermissionOrMemberAccess(InterestPermissions.MatchmakerManage, MemberAccessArea.Communication)).MapWorkspaceEndpoints(InterestTargets.Member);
        group.MapGroup(string.Empty).RequireAuthorization(AuthorizationPolicies.SignedIn).MapWorkspaceEndpoints(InterestTargets.Mine);
        return endpoints;
    }
}
