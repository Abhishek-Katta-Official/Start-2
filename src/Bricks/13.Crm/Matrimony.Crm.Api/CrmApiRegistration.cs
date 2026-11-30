using Matrimony.Crm.BusinessLogicServices;
using Matrimony.Crm.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Crm.Api;

public static class CrmApiRegistration
{
    public static IServiceCollection AddCrmApi(this IServiceCollection services) =>
        services
            .AddCrmBusinessLogic()
            .AddCrmInfrastructure();
}
