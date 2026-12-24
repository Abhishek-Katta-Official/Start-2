using Matrimony.Endpoints.Controllers;
using Matrimony.Verification.BusinessLogicServices;
using Matrimony.Verification.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.Api;

public static class VerificationApiRegistration
{
    public static IServiceCollection AddVerificationApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddVerificationBusinessLogic()
            .AddVerificationSchedule()
            .AddVerificationInfrastructure(configuration)
            .AddBrickControllers(typeof(VerificationApiRegistration).Assembly);
}
