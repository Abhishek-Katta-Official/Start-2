namespace Matrimony.SharedKernel.Payments;

public interface IPaymentOrderService
{
    Task<PaymentCheckout> CreateOrderAsync(PaymentOrderCommand command, CancellationToken cancellationToken);
}
