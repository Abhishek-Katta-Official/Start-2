using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.BusinessLogicServices.Services;
using Matrimony.SharedKernel.History;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Admin.BusinessLogicServices;

public static class AdminBusinessLogicRegistration
{
    public static IServiceCollection AddAdminBusinessLogic(this IServiceCollection services) =>
        services
            .AddScoped<IAuditEntryService, AuditEntryService>()
            .AddScoped<IFieldChangeHistoryService, FieldChangeHistoryService>()
            .AddScoped<IFieldChangeRecorder, FieldChangeHistoryRecorder>()
            .AddScoped<IConfigurationService, ConfigurationService>()
            .AddScoped<IBackOfficeService, BackOfficeService>();
}
