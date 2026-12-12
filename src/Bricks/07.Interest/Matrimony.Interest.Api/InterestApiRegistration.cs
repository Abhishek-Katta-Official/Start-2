using Matrimony.Endpoints.Controllers;
using Matrimony.Interest.BusinessLogicServices;
using Matrimony.Interest.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Interest.Api;

public static class InterestApiRegistration
{
    public static IServiceCollection AddInterestApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddInterestBusinessLogic()
            .AddInterestSchedule()
            .AddInterestInfrastructure(configuration)
            .AddBrickControllers(typeof(InterestApiRegistration).Assembly);
}
