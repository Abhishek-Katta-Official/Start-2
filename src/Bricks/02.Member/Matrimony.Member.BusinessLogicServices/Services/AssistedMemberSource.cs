using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class AssistedMemberSource(IMemberAccountRepository accounts) : IAssistedMemberSource
{
    public async Task<IReadOnlyList<AssistedMember>> ListAsync(CancellationToken cancellationToken) =>
        (await accounts.ListAsync(cancellationToken))
            .Where(member => member.MatchmakerId is not null && !member.IsTerminal)
            .Select(member => new AssistedMember(member.UserId, member.MatchmakerId!.Value))
            .ToList();
}
