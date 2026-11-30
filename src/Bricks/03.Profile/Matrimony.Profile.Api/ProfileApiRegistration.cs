using Matrimony.Profile.BusinessLogicServices;
using Matrimony.Profile.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Profile.Api;

public static class ProfileApiRegistration
{
    public static IServiceCollection AddProfileApi(this IServiceCollection services) =>
        services
            .AddProfileBusinessLogic()
            .AddProfileInfrastructure();
}
