using Matrimony.Endpoints.Controllers;
using Matrimony.Payment.BusinessLogicServices;
using Matrimony.Payment.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Payment.Api;

public static class PaymentApiRegistration
{
    public static IServiceCollection AddPaymentApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddPaymentBusinessLogic()
            .AddPaymentSchedule()
            .AddPaymentInfrastructure(configuration)
            .AddBrickControllers(typeof(PaymentApiRegistration).Assembly);
}
