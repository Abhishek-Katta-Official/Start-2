using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.Infrastructure;

public static class IdentityInfrastructureRegistration
{
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IUserAccountRepository, InMemoryUserAccountRepository>();
}
