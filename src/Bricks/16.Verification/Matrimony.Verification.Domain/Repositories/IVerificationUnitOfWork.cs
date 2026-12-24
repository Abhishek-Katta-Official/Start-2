namespace Matrimony.Verification.Domain.Repositories;

public interface IVerificationUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
