using Matrimony.Matching.Domain.Entities;

namespace Matrimony.Matching.Domain.Repositories;

public interface IMatchRecommendationRepository
{
    void AddRange(IEnumerable<MatchRecommendation> entities);

    void RemoveRange(IEnumerable<MatchRecommendation> entities);

    Task<IReadOnlyList<MatchRecommendation>> ListActiveForMemberOnAsync(Guid memberUserId, DateOnly day, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListDismissedCandidateIdsAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<MatchRecommendation?> FindLatestActiveAsync(Guid memberUserId, Guid candidateUserId, CancellationToken cancellationToken);

    Task<DateTimeOffset?> FindLatestCalculationOnAsync(Guid memberUserId, DateOnly day, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchRecommendation>> ListAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
