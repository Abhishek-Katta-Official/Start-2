using Matrimony.Branch.BusinessLogicServices;
using Matrimony.Branch.Infrastructure;
using Matrimony.Endpoints.Controllers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.Api;

public static class BranchApiRegistration
{
    public static IServiceCollection AddBranchApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBranchBusinessLogic()
            .AddBranchSchedule()
            .AddBranchInfrastructure(configuration)
            .AddBrickControllers(typeof(BranchApiRegistration).Assembly);
}
