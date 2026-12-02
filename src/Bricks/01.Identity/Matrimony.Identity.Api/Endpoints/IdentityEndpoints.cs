using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/identity").WithTags("Identity");
        group.MapSignInEndpoints();
        group.MapRecoveryEndpoints();
        group.MapMyAccountEndpoints();
        group.MapAdministrationEndpoints();
        return endpoints;
    }

    private static void MapAdministrationEndpoints(this RouteGroupBuilder group)
    {
        group.MapUserAdministrationEndpoints();
        group.MapRoleEndpoints();
        group.MapDependentEndpoints();
    }
}
