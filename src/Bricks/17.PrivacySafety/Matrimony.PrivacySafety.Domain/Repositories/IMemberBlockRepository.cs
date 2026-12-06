using Matrimony.PrivacySafety.Domain.Entities;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IMemberBlockRepository
{
    void Add(MemberBlock block);

    Task<MemberBlock?> FindAsync(Guid blockerUserId, Guid blockedUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberBlock>> ListActiveByBlockerAsync(Guid blockerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListRelatedUserIdsAsync(Guid userId, CancellationToken cancellationToken);

    Task<bool> IsBlockedEitherWayAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken);

    Task<int> CountActiveAsync(CancellationToken cancellationToken);
}
