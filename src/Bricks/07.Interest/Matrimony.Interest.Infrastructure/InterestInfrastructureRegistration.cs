using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Interest.Infrastructure;

public static class InterestInfrastructureRegistration
{
    public static IServiceCollection AddInterestInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IInterestRequestRepository, InMemoryInterestRequestRepository>();
}
