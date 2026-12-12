using Matrimony.Endpoints.Controllers;
using Matrimony.Identity.BusinessLogicServices;
using Matrimony.Identity.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.Api;

public static class IdentityApiRegistration
{
    public static IServiceCollection AddIdentityApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddIdentityBusinessLogic(configuration)
            .AddIdentityInfrastructure(configuration)
            .AddBrickControllers(typeof(IdentityApiRegistration).Assembly);
}
