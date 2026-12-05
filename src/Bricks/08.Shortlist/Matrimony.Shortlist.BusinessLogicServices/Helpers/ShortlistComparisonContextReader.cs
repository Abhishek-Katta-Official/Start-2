using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistComparisonContextReader(
    ShortlistAvailability availability,
    IMatchScoreReader scores,
    IInterestConnectionReader connections,
    ILogger<ShortlistComparisonContextReader> logger)
{
    public async Task<ShortlistComparisonContext> ReadAsync(Guid ownerUserId, IReadOnlyList<ShortlistEntry> entries, int maxCandidates, CancellationToken cancellationToken)
    {
        var profiles = new Dictionary<Guid, MatchProfileSnapshot>();
        foreach (var entry in entries)
        {
            if (await availability.FindVisibleAsync(ownerUserId, entry.CandidateUserId, cancellationToken) is { } profile) profiles[entry.CandidateUserId] = profile;
        }
        return new(entries, profiles, await ScoreAsync(ownerUserId, profiles.Keys.ToList(), cancellationToken), await ReadConnectionsAsync(ownerUserId, profiles.Keys, cancellationToken), maxCandidates);
    }

    private async Task<IReadOnlySet<Guid>> ReadConnectionsAsync(Guid ownerUserId, IEnumerable<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        var connected = new HashSet<Guid>();
        foreach (var candidateUserId in candidateUserIds)
        {
            if (await connections.AreConnectedAsync(ownerUserId, candidateUserId, cancellationToken)) connected.Add(candidateUserId);
        }
        return connected;
    }

    private async Task<IReadOnlyDictionary<Guid, MatchScore>?> ScoreAsync(Guid ownerUserId, IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        try
        {
            return candidateUserIds.Count == 0 ? new Dictionary<Guid, MatchScore>() : await scores.ScoreAsync(ownerUserId, candidateUserIds, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Compatibility scores are unavailable; the comparison is returned without them.");
            return null;
        }
    }
}
