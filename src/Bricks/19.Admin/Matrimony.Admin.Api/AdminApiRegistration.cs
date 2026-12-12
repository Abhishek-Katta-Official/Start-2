using Matrimony.Endpoints.Controllers;
using Matrimony.Admin.BusinessLogicServices;
using Matrimony.Admin.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Admin.Api;

public static class AdminApiRegistration
{
    public static IServiceCollection AddAdminApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddAdminBusinessLogic()
            .AddAdminInfrastructure(configuration)
            .AddBrickControllers(typeof(AdminApiRegistration).Assembly);
}
