using Matrimony.Reporting.BusinessLogicServices;
using Matrimony.Reporting.Infrastructure;
using Matrimony.Reporting.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Reporting.Mcp;

public static class ReportingMcpRegistration
{
    public static IServiceCollection AddReportingMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddReportingBusinessLogic()
            .AddReportingInfrastructure(configuration);

    public static IMcpServerBuilder AddReportingTools(this IMcpServerBuilder builder) =>
        builder.WithTools<ReportingTools>();
}
