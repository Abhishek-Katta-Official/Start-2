using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.PrivacySafety;

/// <summary>
/// Brick 17 - PrivacySafety (Trust & Platform).
/// </summary>
public sealed class PrivacySafetyModule : IModule
{
    public string Name => "PrivacySafety";

    public string RoutePrefix => "privacy-safety";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register PrivacySafety application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("PrivacySafetyStatus");
    }
}
