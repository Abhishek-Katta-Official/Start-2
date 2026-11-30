using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.Infrastructure;

public static class VerificationInfrastructureRegistration
{
    public static IServiceCollection AddVerificationInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IVerificationRequestRepository, InMemoryVerificationRequestRepository>();
}
