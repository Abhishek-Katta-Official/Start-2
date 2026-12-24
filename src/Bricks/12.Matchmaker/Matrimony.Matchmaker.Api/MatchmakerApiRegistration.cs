using Matrimony.Endpoints.Controllers;
using Matrimony.Matchmaker.BusinessLogicServices;
using Matrimony.Matchmaker.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.Api;

public static class MatchmakerApiRegistration
{
    public static IServiceCollection AddMatchmakerApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddMatchmakerBusinessLogic()
            .AddMatchmakerSchedule()
            .AddMatchmakerInfrastructure(configuration)
            .AddBrickControllers(typeof(MatchmakerApiRegistration).Assembly);
}
