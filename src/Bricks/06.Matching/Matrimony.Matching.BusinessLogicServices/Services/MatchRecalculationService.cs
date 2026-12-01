using Matrimony.Matching.BusinessLogicServices.Helpers;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.BusinessLogicServices.Mappers;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.Domain.Scoring;
using Matrimony.Matching.DTOs.Responses;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Matching.BusinessLogicServices.Services;

public sealed class MatchRecalculationService(
    MatchPoolLoader poolLoader,
    MemberExclusionsLoader exclusionsLoader,
    IMatchRecommendationRepository recommendations,
    TimeProvider timeProvider) : IMatchRecalculationService
{
    public async Task<int> RecalculateForAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var pool = await poolLoader.LoadAsync(cancellationToken);
        return pool.FindParty(memberUserId) is { } member ? await RecalculatePartyAsync(member, pool, cancellationToken) : 0;
    }

    public async Task<MatchRecalculationResponse> RecalculateAllAsync(CancellationToken cancellationToken)
    {
        var pool = await poolLoader.LoadAsync(cancellationToken);
        var recommendationCount = 0;
        foreach (var profile in pool.Profiles)
        {
            recommendationCount += await RecalculatePartyAsync(pool.PartyOf(profile), pool, cancellationToken);
        }
        return pool.Profiles.Count.MapToRecalculationResponse(recommendationCount);
    }

    private async Task<int> RecalculatePartyAsync(MatchParty member, MatchPool pool, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var exclusions = await exclusionsLoader.LoadAsync(member.UserId, cancellationToken);
        var built = RecommendationBuilder.Build(member, pool, exclusions, now);
        await recommendations.ReplaceForDayAsync(member.UserId, now.ToDateOnly(), built, cancellationToken);
        return built.Count;
    }
}
