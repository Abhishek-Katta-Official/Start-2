using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Activity;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Tenancy;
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
        services.Configure<IdentityPolicyOptions>(configuration.GetSection(IdentityPolicyOptions.SectionName));
        return services.AddIdentityHelpers().AddIdentityServices();
    }

    private static IServiceCollection AddIdentityServices(this IServiceCollection services) =>
        services
            .AddScoped<IUserAccountService, UserAccountService>()
            .AddScoped<IUserAdministrationService, UserAdministrationService>()
            .AddScoped<IOtpSignInService, OtpSignInService>()
            .AddScoped<IRegistrationService, RegistrationService>()
            .AddScoped<IPasswordAuthenticationService, PasswordAuthenticationService>()
            .AddScoped<ISessionService, SessionService>()
            .AddScoped<IAccountService, AccountService>()
            .AddScoped<IRoleService, RoleService>()
            .AddScoped<IUserAccessService, UserAccessService>()
            .AddScoped<ISessionValidator, SessionValidator>()
            .AddScoped<IStaffScopeReader, StaffScopeReader>()
            .AddScoped<IUserDirectory, UserDirectory>()
            .AddScoped<IMemberActivityReader, MemberActivityReader>()
            .AddScoped<IUserDisplayNameReader, UserDisplayNameReader>()
            .AddScoped<IBranchStaffReader, BranchStaffReader>()
            .AddScoped<IBranchWorkCounter, BranchStaffCounter>()
            .AddScoped<ITenantAccessGranter, TenantAccessGranter>()
            .AddScoped<IPermissionReader>(provider => provider.GetRequiredService<EffectiveAccessResolver>())
            .AddSingleton<IAccessTokenIssuer, AccessTokenIssuer>();

    private static IServiceCollection AddIdentityHelpers(this IServiceCollection services) =>
        services
            .AddScoped<OtpChallengeGuard>().AddScoped<OtpSignInCompleter>().AddScoped<UserAccountRegistrar>().AddScoped<AccountRegistrar>()
            .AddScoped<UserLookup>().AddScoped<RoleGranter>().AddScoped<PrimaryRoleSynchronizer>().AddScoped<EffectiveAccessResolver>()
            .AddScoped<AssignmentGuard>().AddScoped<AccessChanges>().AddScoped<AccessReader>().AddScoped<UserDetailsReader>()
            .AddScoped<AccountStatusChanger>().AddScoped<RoleCatalogueReader>().AddScoped<RolePermissionWriter>().AddScoped<ContactManager>()
            .AddScoped<SessionLimiter>().AddScoped<SessionStarter>().AddScoped<SessionIssuer>().AddScoped<RefreshTokenRotator>()
            .AddScoped<CredentialLookup>().AddScoped<CredentialWriter>().AddScoped<PasswordSignInGuard>().AddScoped<LoginAttemptRecorder>()
            .AddScoped<ChallengeIssuer>().AddScoped<ChallengeVerifier>().AddScoped<ChallengeDelivery>().AddScoped<ContactVerificationCompleter>()
            .AddScoped<PasswordPolicy>().AddScoped<DependentAccountRegistrar>().AddScoped<TenantSuspensionGuard>().AddSingleton<PasswordHashing>();
}
