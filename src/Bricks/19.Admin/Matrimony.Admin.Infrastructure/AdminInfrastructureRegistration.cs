using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.Infrastructure.Persistence;
using Matrimony.Admin.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Admin.Infrastructure;

public static class AdminInfrastructureRegistration
{
    public static IServiceCollection AddAdminInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<AdminDbContext>(configuration, AdminDbContext.SchemaName)
            .AddScoped<IAuditEntryRepository, AuditEntryRepository>()
            .AddScoped<IFieldChangeRecordRepository, FieldChangeRecordRepository>()
            .AddScoped<IConfigurationDocumentRepository, ConfigurationDocumentRepository>()
            .AddScoped<IBackOfficeCaseRepository, BackOfficeCaseRepository>();
}
