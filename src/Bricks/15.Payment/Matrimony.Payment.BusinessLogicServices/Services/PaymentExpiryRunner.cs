using Matrimony.Payment.BusinessLogicServices.Helpers;
using Matrimony.Payment.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class PaymentExpiryRunner(IPaymentOrderRepository orders, PaymentOutcomeRecorder outcomes, PaymentCommitter committer, TimeProvider timeProvider)
{
    public const string JobName = "payment.checkout-expiry";

    public const int BatchSize = 500;

    public static Task ExpireDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<PaymentExpiryRunner>().RunAsync(cancellationToken);

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var expired = await orders.ListOpenExpiredAsync(timeProvider.GetUtcNow(), BatchSize, cancellationToken);
        foreach (var order in expired) outcomes.Expire(order);
        await committer.CommitAsync(cancellationToken);
        return expired.Count;
    }
}
