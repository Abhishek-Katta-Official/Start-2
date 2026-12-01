using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Api.Endpoints;

public static class InterestEndpoints
{
    public static IEndpointRouteBuilder MapInterestEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/interests").WithTags("Interest");
        group.MapMemberInterestEndpoints();
        group.MapGroup("/members/{memberUserId:guid}").RequireAuthorization(AuthorizationPolicies.Staff).MapAssistedInterestEndpoints();
        group.MapInterestSettingsEndpoints();
        return endpoints;
    }
}
