using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class AssistedMemberCorrector(IMemberAccountRepository accounts, IMemberUnitOfWork unitOfWork, MemberChangeCommitter committer) : IAssistedMemberCorrector
{
    public async Task CorrectAsync(Guid memberUserId, Guid? matchmakerId, CancellationToken cancellationToken)
    {
        unitOfWork.Reset();
        if (await accounts.FindByUserAsync(memberUserId, cancellationToken) is not { IsTerminal: false } member || member.MatchmakerId == matchmakerId) return;
        member.RestoreMatchmaker(matchmakerId);
        await committer.CommitAsync(cancellationToken);
    }
}
