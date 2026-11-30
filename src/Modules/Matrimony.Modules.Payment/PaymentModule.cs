using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Modules.Payment;

/// <summary>
/// Brick 15 - Payment (Commerce).
/// </summary>
public sealed class PaymentModule : IModule
{
    public string Name => "Payment";

    public string RoutePrefix => "payments";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register Payment application services, repositories and DbContext here.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{RoutePrefix}").WithTags(Name);

        group.MapGet("/status", () => Results.Ok(new { module = Name, status = "ok" }))
             .WithName("PaymentStatus");
    }
}
