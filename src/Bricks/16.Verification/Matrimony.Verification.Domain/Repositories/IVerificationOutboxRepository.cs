using Matrimony.Verification.Domain.Entities;

namespace Matrimony.Verification.Domain.Repositories;

public interface IVerificationOutboxRepository
{
    void Add(VerificationOutboxMessage message);

    Task<IReadOnlyList<VerificationOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
