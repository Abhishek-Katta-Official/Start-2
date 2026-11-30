using Matrimony.Crm.Domain.Repositories;
using Matrimony.Crm.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Crm.Infrastructure;

public static class CrmInfrastructureRegistration
{
    public static IServiceCollection AddCrmInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<ICrmLeadRepository, InMemoryCrmLeadRepository>();
}
