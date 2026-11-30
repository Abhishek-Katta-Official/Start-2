using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Infrastructure.Persistence;
using Matrimony.Verification.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.Infrastructure;

public static class VerificationInfrastructureRegistration
{
    public static IServiceCollection AddVerificationInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<VerificationDbContext>(configuration, VerificationDbContext.SchemaName)
            .AddScoped<IVerificationRequestRepository, VerificationRequestRepository>();
}
