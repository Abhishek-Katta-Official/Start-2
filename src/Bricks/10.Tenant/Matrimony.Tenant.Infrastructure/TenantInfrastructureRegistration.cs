using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Tenant.Infrastructure;

public static class TenantInfrastructureRegistration
{
    public static IServiceCollection AddTenantInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IBureauTenantRepository, InMemoryBureauTenantRepository>();
}
