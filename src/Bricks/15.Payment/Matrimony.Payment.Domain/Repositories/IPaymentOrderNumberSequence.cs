namespace Matrimony.Payment.Domain.Repositories;

public interface IPaymentOrderNumberSequence
{
    Task<string> NextAsync(CancellationToken cancellationToken);
}
