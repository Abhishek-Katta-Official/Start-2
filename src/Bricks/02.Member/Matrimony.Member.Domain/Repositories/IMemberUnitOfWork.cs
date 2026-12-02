namespace Matrimony.Member.Domain.Repositories;

public interface IMemberUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
