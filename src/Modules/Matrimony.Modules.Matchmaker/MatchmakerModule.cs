using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Matchmaker;

/// <summary>
/// Brick 12 - Matchmaker (Bureau Network).
/// </summary>
public sealed class MatchmakerModule : IModule
{
    public string Name => "Matchmaker";

    public string RoutePrefix => "matchmakers";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Matchmaker application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("MatchmakerStatus");
    }
}
