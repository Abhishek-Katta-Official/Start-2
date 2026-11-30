using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Branch;

/// <summary>
/// Brick 11 - Branch (Bureau Network).
/// </summary>
public sealed class BranchModule : IModule
{
    public string Name => "Branch";

    public string RoutePrefix => "branches";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Branch application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("BranchStatus");
    }
}
