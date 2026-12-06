namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IPrivacySafetyUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
