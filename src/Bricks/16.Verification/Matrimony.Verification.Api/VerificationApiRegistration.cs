using Matrimony.Verification.BusinessLogicServices;
using Matrimony.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.Api;

public static class VerificationApiRegistration
{
    public static IServiceCollection AddVerificationApi(this IServiceCollection services) =>
        services
            .AddVerificationBusinessLogic()
            .AddVerificationInfrastructure();
}
