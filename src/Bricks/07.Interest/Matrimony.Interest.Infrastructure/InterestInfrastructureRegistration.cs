using Matrimony.DataLayer;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Infrastructure.Persistence;
using Matrimony.Interest.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Interest.Infrastructure;

public static class InterestInfrastructureRegistration
{
    public static IServiceCollection AddInterestInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<InterestDbContext>(configuration, InterestDbContext.SchemaName)
            .AddScoped<IInterestRequestRepository, InterestRequestRepository>()
            .AddScoped<IEngagementSettingsRepository, EngagementSettingsRepository>();
}
