namespace Matrimony.Identity.Domain.Repositories;

public interface IIdentityUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
