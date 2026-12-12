using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Values;

namespace Matrimony.Interest.Domain.Repositories;

public interface IInterestRequestRepository
{
    InterestRequest Add(InterestRequest entity);

    Task<InterestRequest?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<InterestRequest?> FindByIdempotencyKeyAsync(Guid senderUserId, string idempotencyKey, CancellationToken cancellationToken);

    Task<InterestRequest?> FindOpenAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken);

    Task<InterestRequest?> FindLatestAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken);

    Task<int> CountOpenSentAsync(Guid senderUserId, CancellationToken cancellationToken);

    Task<int> CountOpenReceivedAsync(Guid receiverUserId, CancellationToken cancellationToken);

    Task<int> CountSentSinceAsync(Guid senderUserId, DateTimeOffset since, CancellationToken cancellationToken);

    Task<InterestPage> ListForMemberAsync(InterestListQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListOpenInvolvingAsync(Guid memberUserId, IReadOnlyCollection<Guid> otherUserIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListDueForExpiryAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListDueForExpiryReminderAsync(DateTimeOffset horizon, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListOpenAsync(int skip, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListUnderReviewAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListAcceptedWithoutConnectionAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListContactedCounterpartsAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<InterestReplyBacklog> CountReplyBacklogAsync(Guid receiverUserId, DateTimeOffset overdueBefore, DateTimeOffset now, CancellationToken cancellationToken);

    Task<InterestCounts> CountForMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<string, int>> CountByStatusAsync(CancellationToken cancellationToken);
}
