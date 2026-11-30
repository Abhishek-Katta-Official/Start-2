using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Verification;

/// <summary>
/// Brick 16 - Verification (Trust & Platform).
/// </summary>
public sealed class VerificationModule : IModule
{
    public string Name => "Verification";

    public string RoutePrefix => "verification";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Verification application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("VerificationStatus");
    }
}
