using Matrimony.DataLayer.Health;
using Matrimony.Endpoints.Controllers;

namespace Matrimony.Api.Composition;

public static class BrickEndpointMapping
{
    public static IEndpointRouteBuilder MapBricks(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapBrickControllers().MapPlatformHealthEndpoints();
}
