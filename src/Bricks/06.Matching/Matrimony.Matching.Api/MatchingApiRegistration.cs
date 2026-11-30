using Matrimony.Matching.BusinessLogicServices;
using Matrimony.Matching.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matching.Api;

public static class MatchingApiRegistration
{
    public static IServiceCollection AddMatchingApi(this IServiceCollection services) =>
        services
            .AddMatchingBusinessLogic()
            .AddMatchingInfrastructure();
}
