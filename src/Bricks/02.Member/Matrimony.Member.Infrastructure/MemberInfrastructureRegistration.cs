using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Matrimony.Member.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Member.Infrastructure;

public static class MemberInfrastructureRegistration
{
    public static IServiceCollection AddMemberInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<MemberDbContext>(configuration, MemberDbContext.SchemaName)
            .AddScoped<IMemberAccountRepository, MemberAccountRepository>();
}
