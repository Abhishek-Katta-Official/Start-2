namespace Matrimony.Search.Domain.Repositories;

public interface ISearchUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);

    void DiscardChanges();
}
