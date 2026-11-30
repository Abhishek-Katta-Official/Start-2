using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Profile;

/// <summary>
/// Brick 03 - Profile (Identity & Member).
/// </summary>
public sealed class ProfileModule : IModule
{
    public string Name => "Profile";

    public string RoutePrefix => "profiles";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Profile application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("ProfileStatus");
    }
}
