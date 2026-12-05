namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistUnitOfWork
{
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken);
}
