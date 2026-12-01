using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matching.Infrastructure.Repositories;

public sealed class MatchRecommendationRepository(MatchingDbContext context) : IMatchRecommendationRepository
{
    public void AddRange(IEnumerable<MatchRecommendation> entities) => context.MatchRecommendations.AddRange(entities);

    public void RemoveRange(IEnumerable<MatchRecommendation> entities) => context.MatchRecommendations.RemoveRange(entities);

    public async Task<IReadOnlyList<MatchRecommendation>> ListActiveForMemberOnAsync(Guid memberUserId, DateOnly day, CancellationToken cancellationToken) =>
        await context.MatchRecommendations
            .Where(recommendation => recommendation.MemberUserId == memberUserId && recommendation.RecommendedOn == day && recommendation.Status == RecommendationStatus.Active)
            .OrderByDescending(recommendation => recommendation.Source)
            .ThenByDescending(recommendation => recommendation.Score)
            .ThenBy(recommendation => recommendation.CandidateUserId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListDismissedCandidateIdsAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await context.MatchRecommendations
            .Where(recommendation => recommendation.MemberUserId == memberUserId && recommendation.Status == RecommendationStatus.Dismissed)
            .Select(recommendation => recommendation.CandidateUserId)
            .Distinct()
            .ToListAsync(cancellationToken);

    public Task<MatchRecommendation?> FindLatestActiveAsync(Guid memberUserId, Guid candidateUserId, CancellationToken cancellationToken) =>
        context.MatchRecommendations
            .Where(recommendation => recommendation.MemberUserId == memberUserId && recommendation.CandidateUserId == candidateUserId && recommendation.Status == RecommendationStatus.Active)
            .OrderByDescending(recommendation => recommendation.RecommendedOn)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<DateTimeOffset?> FindLatestCalculationOnAsync(Guid memberUserId, DateOnly day, CancellationToken cancellationToken) =>
        context.MatchRecommendations
            .Where(recommendation => recommendation.MemberUserId == memberUserId && recommendation.RecommendedOn == day)
            .MaxAsync(recommendation => (DateTimeOffset?)recommendation.CreatedOn, cancellationToken);

    public async Task<IReadOnlyList<MatchRecommendation>> ListAsync(CancellationToken cancellationToken) =>
        await context.MatchRecommendations.AsNoTracking().ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
