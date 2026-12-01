using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Persistence;
using Matrimony.Identity.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.Infrastructure;

public static class IdentityInfrastructureRegistration
{
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<IdentityDbContext>(configuration, IdentityDbContext.SchemaName)
            .AddScoped<IUserAccountRepository, UserAccountRepository>()
            .AddScoped<IOtpChallengeRepository, OtpChallengeRepository>()
            .AddScoped<IUserContactRepository, UserContactRepository>()
            .AddScoped<IUserCredentialRepository, UserCredentialRepository>()
            .AddScoped<IUserSessionRepository, UserSessionRepository>()
            .AddScoped<IAccessControlRepository, AccessControlRepository>()
            .AddScoped<ILoginAttemptRepository, LoginAttemptRepository>()
            .AddScoped<IVerificationChallengeRepository, VerificationChallengeRepository>()
            .AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();
}
