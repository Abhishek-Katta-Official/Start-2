using Matrimony.Matching.BusinessLogicServices.Helpers;
using Matrimony.Matching.BusinessLogicServices.Mappers;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.BusinessLogicServices.Services;

public sealed class MatchScoreReader(MatchPoolLoader poolLoader) : IMatchScoreReader
{
    public async Task<IReadOnlyDictionary<Guid, MatchScore>> ScoreAsync(Guid memberUserId, IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        var pool = await poolLoader.LoadAsync(cancellationToken);
        return pool.FindParty(memberUserId) is { } member
            ? pool.Profiles.Where(profile => candidateUserIds.Contains(profile.UserId)).ToDictionary(profile => profile.UserId, profile => pool.Evaluate(member, pool.PartyOf(profile)).MapToScore())
            : new Dictionary<Guid, MatchScore>();
    }
}
