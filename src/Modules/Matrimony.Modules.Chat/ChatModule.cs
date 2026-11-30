using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Chat;

/// <summary>
/// Brick 09 - Chat (Engagement).
/// </summary>
public sealed class ChatModule : IModule
{
    public string Name => "Chat";

    public string RoutePrefix => "chat";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Chat application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("ChatStatus");
    }
}
