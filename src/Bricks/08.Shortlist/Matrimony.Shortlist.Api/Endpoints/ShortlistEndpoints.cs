using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Shortlist.Api.Endpoints;

public static class ShortlistEndpoints
{
    public static IEndpointRouteBuilder MapShortlistEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/shortlists").WithTags("Shortlist");
        group.MapMemberShortlistEndpoints();
        group.MapShortlistListEndpoints();
        group.MapAssistedShortlistEndpoints();
        group.MapShortlistSettingsEndpoints();
        return endpoints;
    }
}
