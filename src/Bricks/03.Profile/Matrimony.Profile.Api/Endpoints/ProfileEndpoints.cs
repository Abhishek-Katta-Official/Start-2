using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileEndpoints
{
    public static IEndpointRouteBuilder MapProfileEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/profiles").WithTags("Profile");
        group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn).MapMyProfileEndpoints();
        group.MapSearchEndpoints();
        group.MapReviewEndpoints();
        group.MapCatalogueEndpoints();
        return endpoints;
    }
}
