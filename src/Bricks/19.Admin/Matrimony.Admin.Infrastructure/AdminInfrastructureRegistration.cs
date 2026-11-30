using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Admin.Infrastructure;

public static class AdminInfrastructureRegistration
{
    public static IServiceCollection AddAdminInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IAuditEntryRepository, InMemoryAuditEntryRepository>();
}
