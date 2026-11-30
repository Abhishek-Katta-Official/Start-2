using Matrimony.Reporting.BusinessLogicServices.Interfaces;
using Matrimony.Reporting.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Reporting.BusinessLogicServices;

public static class ReportingBusinessLogicRegistration
{
    public static IServiceCollection AddReportingBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IReportDefinitionService, ReportDefinitionService>();
}
