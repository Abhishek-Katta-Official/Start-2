using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Integrations.PaymentPlugin.Gateway;
using Matrimony.Integrations.PaymentPlugin.Http;
using Matrimony.Integrations.PaymentPlugin.Options;
using Matrimony.Integrations.PaymentPlugin.Webhooks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Matrimony.Integrations.PaymentPlugin.Registration;

public static class PaymentPluginRegistration
{
    public static IServiceCollection AddPaymentPluginGateway(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PaymentPluginOptions>().Bind(configuration.GetSection(PaymentPluginOptions.SectionName)).ValidateOnStart();
        services.AddSingleton<IValidateOptions<PaymentPluginOptions>, PaymentPluginOptionsValidator>();
        services.AddHttpClient(PaymentPluginRequests.ClientName, ConfigureClient);
        services.TryAddSingleton(TimeProvider.System);
        return services.AddPaymentPluginServices();
    }

    private static IServiceCollection AddPaymentPluginServices(this IServiceCollection services) => services
        .AddSingleton<PaymentPluginTokenProvider>()
        .AddSingleton<PaymentPluginClient>()
        .AddSingleton<PaymentPluginSignatureVerifier>()
        .AddSingleton<PaymentPluginWebhookReader>()
        .AddSingleton<IPaymentGateway, PaymentPluginGateway>();

    private static void ConfigureClient(IServiceProvider provider, HttpClient client)
    {
        var options = provider.GetRequiredService<IOptions<PaymentPluginOptions>>().Value;
        client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
    }
}
