using Matrimony.Crm.BusinessLogicServices.Interfaces;
using Matrimony.Crm.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Crm.BusinessLogicServices;

public static class CrmBusinessLogicRegistration
{
    public static IServiceCollection AddCrmBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<ICrmLeadService, CrmLeadService>();
}
