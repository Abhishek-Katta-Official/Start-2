using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Subscription;

/// <summary>
/// Brick 14 - Subscription (Commerce).
/// </summary>
public sealed class SubscriptionModule : IModule
{
    public string Name => "Subscription";

    public string RoutePrefix => "subscriptions";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Subscription application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("SubscriptionStatus");
    }
}
