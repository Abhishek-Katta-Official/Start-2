using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.DataLayer.Health;

public static class HealthEndpointExtensions
{
    public static IServiceCollection AddPlatformHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var database = new DatabaseHealthCheck(DataLayerRegistration.ResolveConnectionString(configuration));
        services.AddHealthChecks().AddCheck("database", database, tags: [HealthEndpointTags.Ready]);
        return services;
    }

    public static IEndpointRouteBuilder MapPlatformHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks(HealthEndpointTags.LivePath, new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
        endpoints.MapHealthChecks(HealthEndpointTags.ReadyPath, new HealthCheckOptions { Predicate = check => check.Tags.Contains(HealthEndpointTags.Ready) }).AllowAnonymous();
        return endpoints;
    }
}
