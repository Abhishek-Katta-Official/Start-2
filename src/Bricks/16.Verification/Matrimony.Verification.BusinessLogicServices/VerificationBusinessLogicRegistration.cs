using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.BusinessLogicServices;

public static class VerificationBusinessLogicRegistration
{
    public static IServiceCollection AddVerificationBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IVerificationRequestService, VerificationRequestService>();
}
