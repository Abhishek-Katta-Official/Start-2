using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Matrimony.PrivacySafety.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.Infrastructure;

public static class PrivacySafetyInfrastructureRegistration
{
    public static IServiceCollection AddPrivacySafetyInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<PrivacySafetyDbContext>(configuration, PrivacySafetyDbContext.SchemaName)
            .AddScoped<IAbuseReportRepository, AbuseReportRepository>()
            .AddScoped<IMemberBlockRepository, MemberBlockRepository>();
}
