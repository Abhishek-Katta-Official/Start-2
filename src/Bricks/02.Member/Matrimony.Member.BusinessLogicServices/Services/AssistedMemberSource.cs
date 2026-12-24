using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class AssistedMemberSource(IMemberAccountRepository accounts) : IAssistedMemberSource
{
    public async Task<IReadOnlyList<AssistedMember>> ListAsync(CancellationToken cancellationToken) =>
        (await accounts.ListWithMatchmakerAsync(cancellationToken)).Select(member => member.MapToAssistedMember()).ToList();
}
