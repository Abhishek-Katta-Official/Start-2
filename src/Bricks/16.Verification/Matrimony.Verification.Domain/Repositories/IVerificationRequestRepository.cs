using Matrimony.Verification.Domain.Entities;

namespace Matrimony.Verification.Domain.Repositories;

public interface IVerificationRequestRepository
{
    Task AddAsync(VerificationRequest entity, CancellationToken cancellationToken);

    Task<VerificationRequest?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationRequest>> ListAsync(CancellationToken cancellationToken);
}
