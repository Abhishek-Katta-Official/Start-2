using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Matching;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Profile.BusinessLogicServices;

public static class ProfileBusinessLogicRegistration
{
    public static IServiceCollection AddProfileBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services
            .AddScoped<ProfileSearchAccessGuard>()
            .AddScoped<IMemberProfileService, MemberProfileService>()
            .AddScoped<IStaffProfileService, StaffProfileService>()
            .AddScoped<IMatchProfileSource, ProfileMatchSource>();
    }
}
