using Matrimony.Identity.BusinessLogicServices;
using Matrimony.Identity.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.Api;

public static class IdentityApiRegistration
{
    public static IServiceCollection AddIdentityApi(this IServiceCollection services) =>
        services
            .AddIdentityBusinessLogic()
            .AddIdentityInfrastructure();
}
