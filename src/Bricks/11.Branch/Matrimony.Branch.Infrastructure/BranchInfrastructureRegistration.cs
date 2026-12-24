using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Infrastructure.Persistence;
using Matrimony.Branch.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.Infrastructure;

public static class BranchInfrastructureRegistration
{
    public static IServiceCollection AddBranchInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<BranchDbContext>(configuration, BranchDbContext.SchemaName)
            .AddScoped<IBureauBranchRepository, BureauBranchRepository>()
            .AddScoped<IBranchCalendarRepository, BranchCalendarRepository>()
            .AddScoped<IBranchHistoryRepository, BranchHistoryRepository>()
            .AddScoped<IBranchTransferRepository, BranchTransferRepository>()
            .AddScoped<IBranchOutboxRepository, BranchOutboxRepository>()
            .AddScoped<IBranchUnitOfWork, BranchUnitOfWork>();
}
