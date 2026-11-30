using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Matrimony.Shortlist.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Shortlist.Infrastructure;

public static class ShortlistInfrastructureRegistration
{
    public static IServiceCollection AddShortlistInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<ShortlistDbContext>(configuration, ShortlistDbContext.SchemaName)
            .AddScoped<IShortlistEntryRepository, ShortlistEntryRepository>();
}
