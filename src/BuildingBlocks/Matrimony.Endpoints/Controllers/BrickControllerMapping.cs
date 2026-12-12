using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Endpoints.Controllers;

public static class BrickControllerMapping
{
    public static IEndpointRouteBuilder MapBrickControllers(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapControllers();
        return endpoints;
    }
}
