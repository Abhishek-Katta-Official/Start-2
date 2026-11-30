using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Admin.BusinessLogicServices;

public static class AdminBusinessLogicRegistration
{
    public static IServiceCollection AddAdminBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IAuditEntryService, AuditEntryService>();
}
