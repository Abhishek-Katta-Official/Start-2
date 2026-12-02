using Matrimony.DataLayer;
using Matrimony.MemberOnboarding.Domain.Repositories;
using Matrimony.MemberOnboarding.Infrastructure.Persistence;
using Matrimony.MemberOnboarding.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.MemberOnboarding.Infrastructure;

public static class OnboardingInfrastructureRegistration
{
    public static IServiceCollection AddOnboardingInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<MemberOnboardingDbContext>(configuration, MemberOnboardingDbContext.SchemaName)
            .AddScoped<IOnboardingCaseRepository, OnboardingCaseRepository>();
}
