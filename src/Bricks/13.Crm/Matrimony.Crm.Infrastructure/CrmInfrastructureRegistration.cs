using Matrimony.Crm.Domain.Repositories;
using Matrimony.Crm.Infrastructure.Persistence;
using Matrimony.Crm.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Crm.Infrastructure;

public static class CrmInfrastructureRegistration
{
    public static IServiceCollection AddCrmInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<CrmDbContext>(configuration, CrmDbContext.SchemaName)
            .AddScoped<ICrmLeadRepository, CrmLeadRepository>();
}
