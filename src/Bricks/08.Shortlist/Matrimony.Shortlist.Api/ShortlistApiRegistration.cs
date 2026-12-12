using Matrimony.Endpoints.Controllers;
using Matrimony.Shortlist.BusinessLogicServices;
using Matrimony.Shortlist.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Shortlist.Api;

public static class ShortlistApiRegistration
{
    public static IServiceCollection AddShortlistApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddShortlistBusinessLogic()
            .AddShortlistSchedule()
            .AddShortlistInfrastructure(configuration)
            .AddBrickControllers(typeof(ShortlistApiRegistration).Assembly);
}
