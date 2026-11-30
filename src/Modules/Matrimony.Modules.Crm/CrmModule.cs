using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Crm;

/// <summary>
/// Brick 13 - Crm (Bureau Network).
/// </summary>
public sealed class CrmModule : IModule
{
    public string Name => "Crm";

    public string RoutePrefix => "crm";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Crm application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("CrmStatus");
    }
}
