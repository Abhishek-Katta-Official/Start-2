using Matrimony.DataLayer;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Infrastructure.Persistence;
using Matrimony.Search.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.Infrastructure;

public static class SearchInfrastructureRegistration
{
    public static IServiceCollection AddSearchInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<SearchDbContext>(configuration, SearchDbContext.SchemaName)
            .AddScoped<ICandidateSearchDocumentRepository, CandidateSearchDocumentRepository>()
            .AddScoped<ISavedSearchRepository, SavedSearchRepository>()
            .AddScoped<ISearchExecutionRepository, SearchExecutionRepository>()
            .AddScoped<ISearchFieldSettingRepository, SearchFieldSettingRepository>()
            .AddScoped<ISearchUnitOfWork, SearchUnitOfWork>();
}
