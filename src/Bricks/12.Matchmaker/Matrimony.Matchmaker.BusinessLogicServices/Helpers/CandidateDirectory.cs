using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class CandidateDirectory(IMatchProfileSource profiles, IPrivacyPolicyDecider privacy, IMemberStatusReader statuses)
{
    private static readonly IReadOnlyDictionary<Guid, MatchProfileSnapshot> NoCandidates = new Dictionary<Guid, MatchProfileSnapshot>();

    public async Task<IReadOnlyDictionary<Guid, MatchProfileSnapshot>> ListAvailableAsync(Guid memberUserId, IReadOnlyList<Guid> candidateUserIds, CancellationToken cancellationToken) =>
        candidateUserIds.Count > 0 && await ReadWithheldAsync(memberUserId, cancellationToken) is { } withheld
            ? await ListPublishedAsync(candidateUserIds.Except(withheld).ToList(), cancellationToken)
            : NoCandidates;

    private async Task<IReadOnlyDictionary<Guid, MatchProfileSnapshot>> ListPublishedAsync(IReadOnlyList<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        var available = new Dictionary<Guid, MatchProfileSnapshot>();
        var known = await statuses.ListStatusesAsync(candidateUserIds, cancellationToken);
        foreach (var userId in candidateUserIds.Where(userId => !MemberStatusRules.IsStopped(known.GetValueOrDefault(userId))))
            if (await profiles.FindPublishedAsync(userId, cancellationToken) is { } profile) available[userId] = profile;
        return available;
    }

    private async Task<IReadOnlyList<Guid>?> ReadWithheldAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        try
        {
            var withheld = await privacy.ListWithheldSubjectsAsync(memberUserId, PrivacyActions.Discover, cancellationToken);
            return withheld.IsActorRestricted ? null : withheld.UserIds;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return null;
        }
    }
}
