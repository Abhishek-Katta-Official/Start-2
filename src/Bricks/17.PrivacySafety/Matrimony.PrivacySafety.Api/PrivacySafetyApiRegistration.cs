using Matrimony.Endpoints.Controllers;
using Matrimony.PrivacySafety.BusinessLogicServices;
using Matrimony.PrivacySafety.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.Api;

public static class PrivacySafetyApiRegistration
{
    public static IServiceCollection AddPrivacySafetyApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddPrivacySafetyBusinessLogic()
            .AddPrivacySafetySchedule()
            .AddPrivacySafetyInfrastructure(configuration)
            .AddBrickControllers(typeof(PrivacySafetyApiRegistration).Assembly);
}
