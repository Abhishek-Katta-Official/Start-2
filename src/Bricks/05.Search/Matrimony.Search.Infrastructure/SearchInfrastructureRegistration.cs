using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.Infrastructure;

public static class SearchInfrastructureRegistration
{
    public static IServiceCollection AddSearchInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<ISavedSearchRepository, InMemorySavedSearchRepository>();
}
