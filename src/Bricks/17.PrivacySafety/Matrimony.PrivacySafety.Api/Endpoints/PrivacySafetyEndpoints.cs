using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.PrivacySafety.Api.Endpoints;

public static class PrivacySafetyEndpoints
{
    public static IEndpointRouteBuilder MapPrivacySafetyEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/privacy-safety").WithTags("PrivacySafety").RequireAuthorization(AuthorizationPolicies.SignedIn)
            .MapPrivacyPreferenceEndpoints()
            .MapConsentEndpoints()
            .MapBlockEndpoints()
            .MapSafetyReportEndpoints()
            .MapDataSubjectRequestEndpoints()
            .MapModerationEndpoints()
            .MapRestrictionEndpoints()
            .MapPrivacyOversightEndpoints();
        return endpoints;
    }
}
