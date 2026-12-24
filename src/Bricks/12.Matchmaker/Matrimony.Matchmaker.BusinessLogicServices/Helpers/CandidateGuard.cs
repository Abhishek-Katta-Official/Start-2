using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class CandidateGuard(IMatchProfileSource profiles, IPrivacyPolicyDecider privacy, IMemberStatusReader statuses)
{
    public async Task EnsureSuitableAsync(MatchmakerServiceActor staff, Guid candidateUserId, CancellationToken cancellationToken)
    {
        AssignmentRules.EnsureServed(await statuses.FindStatusAsync(staff.MemberUserId, cancellationToken));
        var candidate = await FindAsync(staff, candidateUserId, cancellationToken) ?? throw MatchmakerErrors.CandidateUnavailable();
        ProposalRules.EnsureSuitable(await profiles.FindPublishedAsync(staff.MemberUserId, cancellationToken), candidate);
        if (!await privacy.IsAllowedAsync(staff.MemberUserId, candidateUserId, PrivacyActions.Discover, cancellationToken)) throw MatchmakerErrors.CandidateUnavailable();
    }

    private async Task<MatchProfileSnapshot?> FindAsync(MatchmakerServiceActor staff, Guid candidateUserId, CancellationToken cancellationToken)
    {
        var isSamePerson = candidateUserId == staff.MemberUserId || candidateUserId == staff.UserId;
        return isSamePerson || MemberStatusRules.IsStopped(await statuses.FindStatusAsync(candidateUserId, cancellationToken)) ? null : await profiles.FindPublishedAsync(candidateUserId, cancellationToken);
    }
}
