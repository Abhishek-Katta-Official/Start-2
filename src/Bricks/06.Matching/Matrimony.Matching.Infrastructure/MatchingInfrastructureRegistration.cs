using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.Infrastructure.Persistence;
using Matrimony.Matching.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matching.Infrastructure;

public static class MatchingInfrastructureRegistration
{
    public static IServiceCollection AddMatchingInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<MatchingDbContext>(configuration, MatchingDbContext.SchemaName)
            .AddScoped<IMatchCandidateRepository, MatchCandidateRepository>()
            .AddScoped<IMatchScoringSettingsRepository, MatchScoringSettingsRepository>()
            .AddScoped<IMatchRecommendationRepository, MatchRecommendationRepository>()
            .AddScoped<IMatchOverrideRepository, MatchOverrideRepository>();
}
