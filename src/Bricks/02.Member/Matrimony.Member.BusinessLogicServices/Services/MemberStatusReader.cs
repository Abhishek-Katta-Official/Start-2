using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberStatusReader(IMemberAccountRepository accounts) : IMemberStatusReader
{
    public async Task<string?> FindStatusAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        (await accounts.FindByUserAsync(memberUserId, cancellationToken))?.Status.ToString();
}
