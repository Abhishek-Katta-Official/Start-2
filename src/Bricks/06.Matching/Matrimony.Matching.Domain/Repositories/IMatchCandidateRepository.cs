using Matrimony.Matching.Domain.Entities;

namespace Matrimony.Matching.Domain.Repositories;

public interface IMatchCandidateRepository
{
    Task AddAsync(MatchCandidate entity, CancellationToken cancellationToken);

    Task<MatchCandidate?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchCandidate>> ListAsync(CancellationToken cancellationToken);
}
