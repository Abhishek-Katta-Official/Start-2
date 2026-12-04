namespace Matrimony.Interest.Domain.Repositories;

public interface IInterestUnitOfWork
{
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken);

    Task<string> NextInterestNumberAsync(CancellationToken cancellationToken);
}
