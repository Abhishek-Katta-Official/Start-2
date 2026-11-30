using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Matching;

/// <summary>
/// Brick 06 - Matching (Discovery & Matching).
/// </summary>
public sealed class MatchingModule : IModule
{
    public string Name => "Matching";

    public string RoutePrefix => "matching";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Matching application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("MatchingStatus");
    }
}
