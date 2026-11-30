using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Matrimony.Profile.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Profile.Infrastructure;

public static class ProfileInfrastructureRegistration
{
    public static IServiceCollection AddProfileInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<ProfileDbContext>(configuration, ProfileDbContext.SchemaName)
            .AddScoped<IMemberProfileRepository, MemberProfileRepository>();
}
