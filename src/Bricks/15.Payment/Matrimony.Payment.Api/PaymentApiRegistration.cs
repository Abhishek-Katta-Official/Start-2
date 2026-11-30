using Matrimony.Payment.BusinessLogicServices;
using Matrimony.Payment.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Payment.Api;

public static class PaymentApiRegistration
{
    public static IServiceCollection AddPaymentApi(this IServiceCollection services) =>
        services
            .AddPaymentBusinessLogic()
            .AddPaymentInfrastructure();
}
