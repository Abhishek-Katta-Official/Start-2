using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.Infrastructure;

public static class PrivacySafetyInfrastructureRegistration
{
    public static IServiceCollection AddPrivacySafetyInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IAbuseReportRepository, InMemoryAbuseReportRepository>();
}
