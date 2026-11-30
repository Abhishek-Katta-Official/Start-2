using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Search;

/// <summary>
/// Brick 05 - Search (Discovery & Matching).
/// </summary>
public sealed class SearchModule : IModule
{
    public string Name => "Search";

    public string RoutePrefix => "search";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Search application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("SearchStatus");
    }
}
