using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.BusinessLogicServices;

public static class PrivacySafetyBusinessLogicRegistration
{
    public static IServiceCollection AddPrivacySafetyBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IAbuseReportService, AbuseReportService>();
}
