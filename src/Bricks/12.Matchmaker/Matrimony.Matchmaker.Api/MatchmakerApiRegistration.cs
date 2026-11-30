using Matrimony.Matchmaker.BusinessLogicServices;
using Matrimony.Matchmaker.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.Api;

public static class MatchmakerApiRegistration
{
    public static IServiceCollection AddMatchmakerApi(this IServiceCollection services) =>
        services
            .AddMatchmakerBusinessLogic()
            .AddMatchmakerInfrastructure();
}
