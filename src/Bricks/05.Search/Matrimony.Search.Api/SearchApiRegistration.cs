using Matrimony.Search.BusinessLogicServices;
using Matrimony.Search.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.Api;

public static class SearchApiRegistration
{
    public static IServiceCollection AddSearchApi(this IServiceCollection services) =>
        services
            .AddSearchBusinessLogic()
            .AddSearchInfrastructure();
}
