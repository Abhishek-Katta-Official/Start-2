using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileEndpoints
{
    public static IEndpointRouteBuilder MapProfileEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/profiles").WithTags("Profile");
        group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn).MapProfileWorkspace(ProfileTargets.Mine);
        group.MapGroup($"/members/{{{ProfileTargets.MemberRouteValue}:guid}}").RequireAuthorization(AuthorizationPolicies.PermissionOrMemberAccess(ProfilePermissions.Update, MemberAccessArea.Profile)).MapStaffWorkspace();
        group.MapSharedEndpoints();
        return endpoints;
    }

    private static void MapStaffWorkspace(this RouteGroupBuilder member)
    {
        member.MapProfileWorkspace(ProfileTargets.Member);
        member.MapStaffLifecycleEndpoints();
    }

    private static void MapSharedEndpoints(this RouteGroupBuilder group)
    {
        group.MapSearchEndpoints();
        group.MapReviewEndpoints();
        group.MapProfileCatalogueEndpoints();
        group.MapMediaEndpoints();
        group.MapConfigurationEndpoints();
    }
}
