using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Member.Infrastructure;

public static class MemberInfrastructureRegistration
{
    public static IServiceCollection AddMemberInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IMemberAccountRepository, InMemoryMemberAccountRepository>();
}
