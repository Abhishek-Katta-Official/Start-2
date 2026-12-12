using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Endpoints.Controllers;

public static class BrickControllerRegistration
{
    public static IServiceCollection AddBrickControllers(this IServiceCollection services, Assembly controllerAssembly)
    {
        services.AddControllers().AddApplicationPart(controllerAssembly);
        return services;
    }
}
