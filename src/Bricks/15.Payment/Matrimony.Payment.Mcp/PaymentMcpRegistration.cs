using Matrimony.Payment.BusinessLogicServices;
using Matrimony.Payment.Infrastructure;
using Matrimony.Payment.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Payment.Mcp;

public static class PaymentMcpRegistration
{
    public static IServiceCollection AddPaymentMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddPaymentBusinessLogic()
            .AddPaymentInfrastructure(configuration);

    public static IMcpServerBuilder AddPaymentTools(this IMcpServerBuilder builder) =>
        builder.WithTools<PaymentTools>();
}
