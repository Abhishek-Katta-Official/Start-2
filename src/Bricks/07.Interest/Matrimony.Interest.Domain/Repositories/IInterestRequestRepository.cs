using Matrimony.Interest.Domain.Entities;

namespace Matrimony.Interest.Domain.Repositories;

public interface IInterestRequestRepository
{
    InterestRequest Add(InterestRequest entity);

    Task<InterestRequest?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListForMemberAsync(Guid userId, CancellationToken cancellationToken);

    Task<InterestRequest?> FindOpenBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken);

    Task<DateTimeOffset?> FindLastDeclinedOnAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken);

    Task<int> CountSentSinceAsync(Guid senderUserId, DateTimeOffset since, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListDueForExpiryAsync(DateTimeOffset now, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
