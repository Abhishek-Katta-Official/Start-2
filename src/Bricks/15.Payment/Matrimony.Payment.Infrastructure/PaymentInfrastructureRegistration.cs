using Matrimony.DataLayer;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Infrastructure.Persistence;
using Matrimony.Payment.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Payment.Infrastructure;

public static class PaymentInfrastructureRegistration
{
    public static IServiceCollection AddPaymentInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<PaymentDbContext>(configuration, PaymentDbContext.SchemaName)
            .AddScoped<IPaymentOrderRepository, PaymentOrderRepository>()
            .AddScoped<IPaymentLedgerRepository, PaymentLedgerRepository>()
            .AddScoped<IPaymentSettlementRepository, PaymentSettlementRepository>()
            .AddScoped<IPaymentOrderNumberSequence, PaymentOrderNumberSequence>()
            .AddScoped<IPaymentUnitOfWork, PaymentUnitOfWork>();
}
