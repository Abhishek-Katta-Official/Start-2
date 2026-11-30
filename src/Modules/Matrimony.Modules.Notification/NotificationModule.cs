using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Notification;

/// <summary>
/// Brick 18 - Notification (Trust & Platform).
/// </summary>
public sealed class NotificationModule : IModule
{
    public string Name => "Notification";

    public string RoutePrefix => "notifications";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Notification application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("NotificationStatus");
    }
}
