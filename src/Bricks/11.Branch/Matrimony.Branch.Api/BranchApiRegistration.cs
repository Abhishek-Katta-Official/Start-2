using Matrimony.Endpoints.Controllers;
using Matrimony.Branch.BusinessLogicServices;
using Matrimony.Branch.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.Api;

public static class BranchApiRegistration
{
    public static IServiceCollection AddBranchApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBranchBusinessLogic()
            .AddBranchInfrastructure(configuration)
            .AddBrickControllers(typeof(BranchApiRegistration).Assembly);
}
