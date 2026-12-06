namespace Matrimony.SharedKernel.Payments;

public interface IPaymentEventSubscriber
{
    Task HandleAsync(PaymentEventEnvelope paymentEvent, CancellationToken cancellationToken);
}
