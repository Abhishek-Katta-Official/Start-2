using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Payment.BusinessLogicServices;

public static class PaymentBusinessLogicRegistration
{
    public static IServiceCollection AddPaymentBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IPaymentTransactionService, PaymentTransactionService>();
}
