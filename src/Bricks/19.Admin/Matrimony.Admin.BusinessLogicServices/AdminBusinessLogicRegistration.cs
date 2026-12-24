using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.History;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Admin.BusinessLogicServices;

public static class AdminBusinessLogicRegistration
{
    public static IServiceCollection AddAdminBusinessLogic(this IServiceCollection services)
    {
        services.TryAddScoped<StaffMemberGuard>();
        return services
            .AddScoped<IAuditEntryService, AuditEntryService>()
            .AddScoped<IFieldChangeHistoryService, FieldChangeHistoryService>()
            .AddScoped<IFieldChangeRecorder, FieldChangeHistoryRecorder>()
            .AddScoped<IConfigurationService, ConfigurationService>()
            .AddScoped<IBackOfficeService, BackOfficeService>();
    }
}
