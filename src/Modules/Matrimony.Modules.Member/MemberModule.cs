using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Member;

/// <summary>
/// Brick 02 - Member (Identity & Member).
/// </summary>
public sealed class MemberModule : IModule
{
    public string Name => "Member";

    public string RoutePrefix => "members";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Member application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("MemberStatus");
    }
}
