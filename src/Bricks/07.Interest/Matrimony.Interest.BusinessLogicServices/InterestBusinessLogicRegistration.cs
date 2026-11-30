using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Interest.BusinessLogicServices;

public static class InterestBusinessLogicRegistration
{
    public static IServiceCollection AddInterestBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IInterestRequestService, InterestRequestService>();
}
