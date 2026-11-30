using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Payment.Infrastructure;

public static class PaymentInfrastructureRegistration
{
    public static IServiceCollection AddPaymentInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IPaymentTransactionRepository, InMemoryPaymentTransactionRepository>();
}
