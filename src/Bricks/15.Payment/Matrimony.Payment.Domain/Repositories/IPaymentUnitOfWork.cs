namespace Matrimony.Payment.Domain.Repositories;

public interface IPaymentUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
