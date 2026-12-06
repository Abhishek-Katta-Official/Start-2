namespace Matrimony.Payment.BusinessLogicServices.Interfaces;

public interface IPaymentWebhookService
{
    Task<bool> ReceiveAsync(string provider, string payload, string signature, CancellationToken cancellationToken);
}
