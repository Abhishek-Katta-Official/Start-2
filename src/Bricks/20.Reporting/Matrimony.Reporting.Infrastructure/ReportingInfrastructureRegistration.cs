using Matrimony.Reporting.Domain.Repositories;
using Matrimony.Reporting.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Reporting.Infrastructure;

public static class ReportingInfrastructureRegistration
{
    public static IServiceCollection AddReportingInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IReportDefinitionRepository, InMemoryReportDefinitionRepository>();
}
