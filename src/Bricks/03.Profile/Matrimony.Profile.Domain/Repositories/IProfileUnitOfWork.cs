namespace Matrimony.Profile.Domain.Repositories;

public interface IProfileUnitOfWork
{
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken);

    void DiscardChanges();
}
