using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Infrastructure.Persistence;
using Matrimony.Search.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.Infrastructure;

public static class SearchInfrastructureRegistration
{
    public static IServiceCollection AddSearchInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<SearchDbContext>(configuration, SearchDbContext.SchemaName)
            .AddScoped<ISavedSearchRepository, SavedSearchRepository>();
}
