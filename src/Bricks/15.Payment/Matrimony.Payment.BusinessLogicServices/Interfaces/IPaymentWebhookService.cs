namespace Matrimony.Payment.BusinessLogicServices.Interfaces;

public interface IPaymentWebhookService
{
    Task<bool> ReceiveAsync(string provider, string payload, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken);
}
