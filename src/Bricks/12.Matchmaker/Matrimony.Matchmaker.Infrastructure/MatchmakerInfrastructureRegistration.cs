using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Matrimony.Matchmaker.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.Infrastructure;

public static class MatchmakerInfrastructureRegistration
{
    public static IServiceCollection AddMatchmakerInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<MatchmakerDbContext>(configuration, MatchmakerDbContext.MigrationHistorySchemaName)
            .AddScoped<IMatchmakerStaffRepository, MatchmakerStaffRepository>()
            .AddScoped<IMatchmakerAssignmentRepository, MatchmakerAssignmentRepository>()
            .AddScoped<IMatchmakerDelegationRepository, MatchmakerDelegationRepository>()
            .AddScoped<IMatchmakerProposalRepository, MatchmakerProposalRepository>()
            .AddScoped<IMatchmakerActivityRepository, MatchmakerActivityRepository>()
            .AddScoped<IMatchmakerOutboxRepository, MatchmakerOutboxRepository>()
            .AddScoped<IMatchmakerMemberEraser, MatchmakerMemberEraser>()
            .AddScoped<IMatchmakerUnitOfWork, MatchmakerUnitOfWork>();
}
