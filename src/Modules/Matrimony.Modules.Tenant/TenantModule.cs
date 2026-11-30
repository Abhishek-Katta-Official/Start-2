using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Tenant;

/// <summary>
/// Brick 10 - Tenant (Bureau Network).
/// </summary>
public sealed class TenantModule : IModule
{
    public string Name => "Tenant";

    public string RoutePrefix => "tenants";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Tenant application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("TenantStatus");
    }
}
