using Matrimony.Endpoints.Controllers;
using Matrimony.Reporting.BusinessLogicServices;
using Matrimony.Reporting.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Reporting.Api;

public static class ReportingApiRegistration
{
    public static IServiceCollection AddReportingApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddReportingBusinessLogic()
            .AddReportingInfrastructure(configuration)
            .AddBrickControllers(typeof(ReportingApiRegistration).Assembly);
}
