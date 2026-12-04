using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IMemberShortlistRepository
{
    MemberShortlist Add(MemberShortlist entity);

    void Remove(MemberShortlist entity);

    Task<MemberShortlist?> FindAsync(Guid shortlistId, CancellationToken cancellationToken);

    Task<MemberShortlist?> FindDefaultAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberShortlist>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
