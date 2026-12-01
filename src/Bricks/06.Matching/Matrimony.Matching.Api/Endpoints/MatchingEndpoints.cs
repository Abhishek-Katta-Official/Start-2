using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Matching.Api.Endpoints;

public static class MatchingEndpoints
{
    public static IEndpointRouteBuilder MapMatchingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/matching").WithTags("Matching");
        group.MapRecommendationEndpoints();
        group.MapOverrideEndpoints();
        group.MapScoringSettingsEndpoints();
        group.MapCandidateEndpoints();
        return endpoints;
    }
}
