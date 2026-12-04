using Matrimony.DataLayer;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Matrimony.Shortlist.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Shortlist.Infrastructure;

public static class ShortlistInfrastructureRegistration
{
    public static IServiceCollection AddShortlistInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<ShortlistDbContext>(configuration, ShortlistDbContext.SchemaName)
            .AddScoped<IMemberShortlistRepository, MemberShortlistRepository>()
            .AddScoped<IShortlistEntryRepository, ShortlistEntryRepository>()
            .AddScoped<IShortlistSettingsRepository, ShortlistSettingsRepository>();
}
