using Matrimony.Endpoints.Controllers;
using Matrimony.Search.BusinessLogicServices;
using Matrimony.Search.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.Api;

public static class SearchApiRegistration
{
    public static IServiceCollection AddSearchApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddSearchBusinessLogic()
            .AddSearchSchedule()
            .AddSearchInfrastructure(configuration)
            .AddBrickControllers(typeof(SearchApiRegistration).Assembly);
}
