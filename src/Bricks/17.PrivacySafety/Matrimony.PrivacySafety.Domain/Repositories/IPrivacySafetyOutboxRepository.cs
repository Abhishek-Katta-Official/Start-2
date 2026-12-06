using Matrimony.PrivacySafety.Domain.Entities;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IPrivacySafetyOutboxRepository
{
    void Add(PrivacySafetyOutboxMessage message);

    Task<IReadOnlyList<PrivacySafetyOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
