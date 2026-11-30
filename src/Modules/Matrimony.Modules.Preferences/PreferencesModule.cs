using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Preferences;

/// <summary>
/// Brick 04 - Preferences (Identity & Member).
/// </summary>
public sealed class PreferencesModule : IModule
{
    public string Name => "Preferences";

    public string RoutePrefix => "preferences";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Preferences application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("PreferencesStatus");
    }
}
