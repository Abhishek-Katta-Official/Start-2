using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.BusinessLogicServices.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Identity.BusinessLogicServices;

public static class IdentityBusinessLogicRegistration
{
    public static IServiceCollection AddIdentityBusinessLogic(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<OtpOptions>(configuration.GetSection(OtpOptions.SectionName));
        return services.AddIdentityServices();
    }

    private static IServiceCollection AddIdentityServices(this IServiceCollection services) =>
        services
            .AddScoped<OtpChallengeGuard>()
            .AddScoped<UserAccountRegistrar>()
            .AddScoped<IUserAccountService, UserAccountService>()
            .AddScoped<IUserAdministrationService, UserAdministrationService>()
            .AddScoped<IOtpSignInService, OtpSignInService>()
            .AddSingleton<IAccessTokenIssuer, AccessTokenIssuer>();
}
