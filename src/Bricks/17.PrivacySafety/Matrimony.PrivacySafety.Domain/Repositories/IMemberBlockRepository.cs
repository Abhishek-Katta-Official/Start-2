using Matrimony.PrivacySafety.Domain.Entities;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IMemberBlockRepository
{
    void Add(MemberBlock block);

    void Remove(MemberBlock block);

    Task<MemberBlock?> FindAsync(Guid blockerUserId, Guid blockedUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberBlock>> ListByBlockerAsync(Guid blockerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListRelatedUserIdsAsync(Guid userId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
