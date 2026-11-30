using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.BusinessLogicServices;

public static class SearchBusinessLogicRegistration
{
    public static IServiceCollection AddSearchBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<ISavedSearchService, SavedSearchService>();
}
