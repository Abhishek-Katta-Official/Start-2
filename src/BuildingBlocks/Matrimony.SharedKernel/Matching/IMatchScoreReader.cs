namespace Matrimony.SharedKernel.Matching;

public interface IMatchScoreReader
{
    Task<IReadOnlyDictionary<Guid, MatchScore>> ScoreAsync(Guid memberUserId, IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken);
}
