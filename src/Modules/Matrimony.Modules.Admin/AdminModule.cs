using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Admin;

/// <summary>
/// Brick 19 - Admin (Trust & Platform).
/// </summary>
public sealed class AdminModule : IModule
{
    public string Name => "Admin";

    public string RoutePrefix => "admin";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Admin application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("AdminStatus");
    }
}
