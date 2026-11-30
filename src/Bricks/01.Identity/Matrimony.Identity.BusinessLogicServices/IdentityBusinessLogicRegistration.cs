using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.BusinessLogicServices;

public static class IdentityBusinessLogicRegistration
{
    public static IServiceCollection AddIdentityBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IUserAccountService, UserAccountService>();
}
