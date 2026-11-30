using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Shortlist.Infrastructure;

public static class ShortlistInfrastructureRegistration
{
    public static IServiceCollection AddShortlistInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IShortlistEntryRepository, InMemoryShortlistEntryRepository>();
}
