using Matrimony.Reporting.Domain.Repositories;
using Matrimony.Reporting.Infrastructure.Persistence;
using Matrimony.Reporting.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Reporting.Infrastructure;

public static class ReportingInfrastructureRegistration
{
    public static IServiceCollection AddReportingInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<ReportingDbContext>(configuration, ReportingDbContext.SchemaName)
            .AddScoped<IReportDefinitionRepository, ReportDefinitionRepository>();
}
