using Matrimony.Endpoints.Controllers;
using Matrimony.MemberOnboarding.BusinessLogicServices;
using Matrimony.MemberOnboarding.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.MemberOnboarding.Api;

public static class OnboardingApiRegistration
{
    public static IServiceCollection AddMemberOnboardingSystem(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddOnboardingBusinessLogic()
            .AddOnboardingInfrastructure(configuration)
            .AddBrickControllers(typeof(OnboardingApiRegistration).Assembly);
}
