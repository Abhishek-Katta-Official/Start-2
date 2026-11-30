using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.Infrastructure;

public static class BranchInfrastructureRegistration
{
    public static IServiceCollection AddBranchInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IBureauBranchRepository, InMemoryBureauBranchRepository>();
}
