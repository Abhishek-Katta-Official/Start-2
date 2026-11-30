using Matrimony.Branch.BusinessLogicServices;
using Matrimony.Branch.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.Api;

public static class BranchApiRegistration
{
    public static IServiceCollection AddBranchApi(this IServiceCollection services) =>
        services
            .AddBranchBusinessLogic()
            .AddBranchInfrastructure();
}
