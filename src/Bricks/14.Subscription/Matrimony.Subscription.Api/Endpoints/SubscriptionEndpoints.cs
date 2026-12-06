using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Subscription.Api.Endpoints;

public static class SubscriptionEndpoints
{
    public static IEndpointRouteBuilder MapSubscriptionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/subscriptions").WithTags("Subscription")
            .MapMemberSubscriptionEndpoints()
            .MapPlanCatalogueEndpoints()
            .MapSubscriptionAdministrationEndpoints();
        return endpoints;
    }
}
