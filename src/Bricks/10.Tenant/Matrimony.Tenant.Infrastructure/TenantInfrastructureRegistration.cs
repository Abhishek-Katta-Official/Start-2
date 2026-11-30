using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Infrastructure.Persistence;
using Matrimony.Tenant.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Tenant.Infrastructure;

public static class TenantInfrastructureRegistration
{
    public static IServiceCollection AddTenantInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<TenantDbContext>(configuration, TenantDbContext.SchemaName)
            .AddScoped<IBureauTenantRepository, BureauTenantRepository>();
}
