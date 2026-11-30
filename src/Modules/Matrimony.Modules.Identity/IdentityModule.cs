using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Identity;

/// <summary>
/// Brick 01 - Identity (Identity & Member).
/// </summary>
public sealed class IdentityModule : IModule
{
    public string Name => "Identity";

    public string RoutePrefix => "identity";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Identity application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("IdentityStatus");
    }
}
