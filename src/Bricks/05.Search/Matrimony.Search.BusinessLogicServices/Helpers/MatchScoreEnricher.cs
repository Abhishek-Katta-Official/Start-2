using Matrimony.SharedKernel.Matching;
using Microsoft.Extensions.Logging;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class MatchScoreEnricher(IMatchScoreReader reader, ILogger<MatchScoreEnricher> logger)
{
    public async Task<IReadOnlyDictionary<Guid, MatchScore>?> ScoreAsync(Guid memberUserId, IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        try
        {
            return candidateUserIds.Count == 0 ? new Dictionary<Guid, MatchScore>() : await reader.ScoreAsync(memberUserId, candidateUserIds, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Compatibility scores are unavailable; search results are returned without them.");
            return null;
        }
    }
}
