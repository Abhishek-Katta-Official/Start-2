using Matrimony.DataLayer;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Matrimony.PrivacySafety.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.Infrastructure;

public static class PrivacySafetyInfrastructureRegistration
{
    public static IServiceCollection AddPrivacySafetyInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<PrivacySafetyDbContext>(configuration, PrivacySafetyDbContext.SchemaName)
            .AddScoped<IMemberBlockRepository, MemberBlockRepository>()
            .AddScoped<IConsentCatalogueRepository, ConsentCatalogueRepository>()
            .AddScoped<IConsentRecordRepository, ConsentRecordRepository>()
            .AddScoped<IPrivacyPreferenceRepository, PrivacyPreferenceRepository>()
            .AddScoped<ISafetyReportRepository, SafetyReportRepository>()
            .AddScoped<IModerationCaseRepository, ModerationCaseRepository>()
            .AddScoped<ISafetyRestrictionRepository, SafetyRestrictionRepository>()
            .AddScoped<IDataSubjectRequestRepository, DataSubjectRequestRepository>()
            .AddScoped<IPrivacyAuditRepository, PrivacyAuditRepository>()
            .AddScoped<IPrivacySafetyOutboxRepository, PrivacySafetyOutboxRepository>()
            .AddScoped<IPrivacySafetyUnitOfWork, PrivacySafetyUnitOfWork>();
}
