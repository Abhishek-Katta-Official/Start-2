using Matrimony.Payment.BusinessLogicServices.Helpers;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Payments;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Payment.BusinessLogicServices;

public static class PaymentBusinessLogicRegistration
{
    public static IServiceCollection AddPaymentBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services
            .AddScoped<PaymentCommitter>().AddScoped<PaymentOutcomeRecorder>().AddScoped<GatewayCheckout>().AddScoped<WebhookJudge>()
            .AddScoped<IPaymentOrderService, PaymentOrderService>()
            .AddScoped<IPaymentWebhookService, PaymentWebhookService>()
            .AddScoped<IPaymentQueryService, PaymentQueryService>()
            .AddScoped<PaymentOutboxDispatcher>()
            .AddScoped<PaymentExpiryRunner>();
    }

    public static IServiceCollection AddPaymentSchedule(this IServiceCollection services) =>
        services.AddHostedService<PaymentSchedule>();
}
