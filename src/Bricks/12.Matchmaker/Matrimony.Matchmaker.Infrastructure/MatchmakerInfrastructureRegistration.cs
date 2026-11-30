using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.Infrastructure;

public static class MatchmakerInfrastructureRegistration
{
    public static IServiceCollection AddMatchmakerInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IMatchmakerStaffRepository, InMemoryMatchmakerStaffRepository>();
}
