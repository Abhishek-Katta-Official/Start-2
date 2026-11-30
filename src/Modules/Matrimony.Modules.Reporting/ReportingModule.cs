using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Reporting;

/// <summary>
/// Brick 20 - Reporting (Trust & Platform).
/// </summary>
public sealed class ReportingModule : IModule
{
    public string Name => "Reporting";

    public string RoutePrefix => "reporting";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Reporting application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("ReportingStatus");
    }
}
