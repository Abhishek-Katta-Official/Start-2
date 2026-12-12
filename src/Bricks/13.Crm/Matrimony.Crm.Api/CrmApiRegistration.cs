using Matrimony.Endpoints.Controllers;
using Matrimony.Crm.BusinessLogicServices;
using Matrimony.Crm.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Crm.Api;

public static class CrmApiRegistration
{
    public static IServiceCollection AddCrmApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddCrmBusinessLogic()
            .AddCrmInfrastructure(configuration)
            .AddBrickControllers(typeof(CrmApiRegistration).Assembly);
}
