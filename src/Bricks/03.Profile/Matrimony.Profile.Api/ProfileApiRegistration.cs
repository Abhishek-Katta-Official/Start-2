using Matrimony.Endpoints.Controllers;
using Matrimony.Profile.BusinessLogicServices;
using Matrimony.Profile.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Profile.Api;

public static class ProfileApiRegistration
{
    public static IServiceCollection AddProfileApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddProfileBusinessLogic()
            .AddProfileOutboxDispatch()
            .AddProfileInfrastructure(configuration)
            .AddBrickControllers(typeof(ProfileApiRegistration).Assembly);
}
