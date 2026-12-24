using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberMatchmakerSubscriber(IMemberAccountRepository accounts, MemberChangeCommitter committer) : IMatchmakerEventSubscriber
{
    public async Task HandleAsync(MatchmakerEventEnvelope matchmakerEvent, CancellationToken cancellationToken)
    {
        var member = await accounts.FindByUserAsync(matchmakerEvent.MemberUserId, cancellationToken);
        var isChanged = matchmakerEvent.EventType switch
        {
            MatchmakerEventTypes.Assigned => member?.FollowMatchmaker(matchmakerEvent.MatchmakerId),
            MatchmakerEventTypes.AssignmentEnded => member?.LeaveMatchmaker(matchmakerEvent.MatchmakerId),
            _ => false,
        };
        if (isChanged is true) await committer.CommitAsync(member!.Id, cancellationToken);
    }
}
