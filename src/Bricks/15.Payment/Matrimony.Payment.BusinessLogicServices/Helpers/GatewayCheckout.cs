using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Payment.BusinessLogicServices.Mappers;
using Matrimony.Payment.Domain.Entities;
using PaymentOrder = Matrimony.Payment.Domain.Entities.PaymentOrder;
using Matrimony.SharedKernel.Payments;

namespace Matrimony.Payment.BusinessLogicServices.Helpers;

public sealed class GatewayCheckout(IPaymentGateway gateway, PaymentOutcomeRecorder outcomes)
{
    public async Task<PaymentCheckout> StartAsync(PaymentOrder order, CancellationToken cancellationToken)
    {
        var created = await gateway.CreateOrderAsync(new PaymentOrderRequest(order.OrderNumber, order.AmountMinorUnits, order.Currency, string.Empty), cancellationToken);
        order.AttachGateway(gateway.Name, created.GatewayOrderId);
        outcomes.Apply(order, created.Status, created.GatewayOrderId);
        return order.MapToCheckout(created.CheckoutUrl);
    }
}
