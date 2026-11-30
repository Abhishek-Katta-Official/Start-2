using Matrimony.Reporting.BusinessLogicServices;
using Matrimony.Reporting.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Reporting.Api;

public static class ReportingApiRegistration
{
    public static IServiceCollection AddReportingApi(this IServiceCollection services) =>
        services
            .AddReportingBusinessLogic()
            .AddReportingInfrastructure();
}
