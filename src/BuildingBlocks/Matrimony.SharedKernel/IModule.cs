using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.SharedKernel;

/// <summary>
/// Contract every product brick implements so the API host can register it.
/// </summary>
public interface IModule
{
    /// <summary>Module name, e.g. "Identity".</summary>
    string Name { get; }

    /// <summary>Route prefix under /api, e.g. "identity".</summary>
    string RoutePrefix { get; }

    void RegisterServices(IServiceCollection services, IConfiguration configuration);

    void MapEndpoints(IEndpointRouteBuilder endpoints);
}
