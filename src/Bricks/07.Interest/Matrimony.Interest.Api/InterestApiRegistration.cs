using Matrimony.Interest.BusinessLogicServices;
using Matrimony.Interest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Interest.Api;

public static class InterestApiRegistration
{
    public static IServiceCollection AddInterestApi(this IServiceCollection services) =>
        services
            .AddInterestBusinessLogic()
            .AddInterestInfrastructure();
}
