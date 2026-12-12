using Matrimony.Interest.Domain.Entities;

namespace Matrimony.Interest.Domain.Repositories;

public interface IInterestConnectionRepository
{
    InterestConnection Add(InterestConnection entity);

    Task<InterestConnection?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<InterestConnection?> FindOpenBetweenAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListActiveCounterpartsAsync(Guid memberUserId, IReadOnlyCollection<Guid> otherMemberUserIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestConnection>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestConnection>> ListOpenAsync(int skip, int take, CancellationToken cancellationToken);

    Task<int> CountOpenAsync(CancellationToken cancellationToken);
}
