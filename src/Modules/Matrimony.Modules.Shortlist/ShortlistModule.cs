using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Shortlist;

/// <summary>
/// Brick 08 - Shortlist (Engagement).
/// </summary>
public sealed class ShortlistModule : IModule
{
    public string Name => "Shortlist";

    public string RoutePrefix => "shortlists";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Shortlist application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("ShortlistStatus");
    }
}
