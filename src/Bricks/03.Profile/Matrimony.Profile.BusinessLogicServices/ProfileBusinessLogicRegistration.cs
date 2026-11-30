using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Profile.BusinessLogicServices;

public static class ProfileBusinessLogicRegistration
{
    public static IServiceCollection AddProfileBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IMemberProfileService, MemberProfileService>();
}
