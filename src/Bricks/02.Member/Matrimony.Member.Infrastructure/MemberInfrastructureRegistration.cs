using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Matrimony.Member.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Member.Infrastructure;

public static class MemberInfrastructureRegistration
{
    public static IServiceCollection AddMemberInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<MemberDbContext>(configuration, MemberDbContext.SchemaName)
            .AddScoped<IMemberUnitOfWork, MemberUnitOfWork>()
            .AddScoped<IMemberAccountRepository, MemberAccountRepository>()
            .AddScoped<IMemberUserRepository, MemberUserRepository>()
            .AddScoped<IMemberAccessGrantRepository, MemberAccessGrantRepository>()
            .AddScoped<IMemberTenantRepository, MemberTenantRepository>()
            .AddScoped<IMemberStatusHistoryRepository, MemberStatusHistoryRepository>()
            .AddScoped<IMemberRegistrationRepository, MemberRegistrationRepository>()
            .AddScoped<IMemberRecordRepository, MemberRecordRepository>()
            .AddScoped<IMemberTagRepository, MemberTagRepository>()
            .AddScoped<IMemberDeletionRequestRepository, MemberDeletionRequestRepository>()
            .AddScoped<IMemberNumberSequenceRepository, MemberNumberSequenceRepository>()
            .AddScoped<IMemberOutboxRepository, MemberOutboxRepository>()
            .AddScoped<IMemberFieldSettingRepository, MemberFieldSettingRepository>();
}
