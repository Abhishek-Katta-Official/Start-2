using Matrimony.Payment.BusinessLogicServices.Helpers;
using Matrimony.Payment.BusinessLogicServices.Mappers;
using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.SharedKernel.Payments;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class PaymentOrderService(IPaymentOrderRepository orders, IPaymentOrderNumberSequence numbers, GatewayCheckout checkout, PaymentCommitter committer, TimeProvider timeProvider) : IPaymentOrderService
{
    public async Task<PaymentCheckout> CreateOrderAsync(PaymentOrderCommand command, CancellationToken cancellationToken) =>
        (await orders.FindByIdempotencyKeyAsync(command.IdempotencyKey, cancellationToken))?.MapToCheckout(null) ?? await StartNewAsync(command, cancellationToken);

    private async Task<PaymentCheckout> StartNewAsync(PaymentOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await OpenAsync(command, cancellationToken);
        var started = await checkout.StartAsync(order, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return started;
    }

    private async Task<PaymentOrder> OpenAsync(PaymentOrderCommand command, CancellationToken cancellationToken)
    {
        var order = PaymentOrder.Open(command.MapToOpening(await numbers.NextAsync(cancellationToken)), timeProvider.GetUtcNow());
        orders.Add(order);
        await committer.CommitAsync(cancellationToken);
        return order;
    }
}
