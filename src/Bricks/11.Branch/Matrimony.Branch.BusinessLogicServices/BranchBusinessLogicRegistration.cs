using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Directory;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.BusinessLogicServices;

public static class BranchBusinessLogicRegistration
{
    public static IServiceCollection AddBranchBusinessLogic(this IServiceCollection services) =>
        services
            .AddScoped<IBureauBranchService, BureauBranchService>()
            .AddScoped<IBranchDirectory, BranchDirectory>();
}
