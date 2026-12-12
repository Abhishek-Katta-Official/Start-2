using Matrimony.Endpoints.Controllers;
using Matrimony.Matching.BusinessLogicServices;
using Matrimony.Matching.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matching.Api;

public static class MatchingApiRegistration
{
    public static IServiceCollection AddMatchingApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddMatchingBusinessLogic()
            .AddMatchingDailyRecalculation()
            .AddMatchingInfrastructure(configuration)
            .AddBrickControllers(typeof(MatchingApiRegistration).Assembly);
}
