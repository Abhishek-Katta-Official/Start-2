namespace Matrimony.Member.Domain.Repositories;

public interface IMemberUnitOfWork
{
    void Reset();

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
