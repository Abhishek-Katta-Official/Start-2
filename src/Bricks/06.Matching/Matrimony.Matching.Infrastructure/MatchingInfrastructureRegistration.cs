using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matching.Infrastructure;

public static class MatchingInfrastructureRegistration
{
    public static IServiceCollection AddMatchingInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IMatchCandidateRepository, InMemoryMatchCandidateRepository>();
}
