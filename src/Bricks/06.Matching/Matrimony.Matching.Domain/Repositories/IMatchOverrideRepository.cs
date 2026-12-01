using Matrimony.Matching.Domain.Entities;

namespace Matrimony.Matching.Domain.Repositories;

public interface IMatchOverrideRepository
{
    MatchOverride Add(MatchOverride entity);

    void Remove(MatchOverride entity);

    Task<MatchOverride?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchOverride>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
