using Matrimony.Matching.Domain.Entities;

namespace Matrimony.Matching.Domain.Repositories;

public interface IMatchScoringSettingsRepository
{
    MatchScoringSettings Add(MatchScoringSettings entity);

    Task<MatchScoringSettings?> FindCurrentAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
