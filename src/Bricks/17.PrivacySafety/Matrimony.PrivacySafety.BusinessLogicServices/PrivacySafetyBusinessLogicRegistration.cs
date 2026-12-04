using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Safety;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.PrivacySafety.BusinessLogicServices;

public static class PrivacySafetyBusinessLogicRegistration
{
    public static IServiceCollection AddPrivacySafetyBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services
            .AddScoped<IAbuseReportService, AbuseReportService>()
            .AddScoped<IMemberBlockService, MemberBlockService>()
            .AddScoped<IMemberBlockReader, MemberBlockReader>();
    }
}
