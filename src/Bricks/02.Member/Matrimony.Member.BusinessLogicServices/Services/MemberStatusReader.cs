using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberStatusReader(IMemberAccountRepository accounts) : IMemberStatusReader
{
    public async Task<string?> FindStatusAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        (await accounts.FindByUserAsync(memberUserId, cancellationToken))?.Status.ToString();

    public async Task<IReadOnlyDictionary<Guid, string>> ListStatusesAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken) =>
        memberUserIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await accounts.ListByUsersAsync(memberUserIds, cancellationToken)).GroupBy(member => member.UserId).ToDictionary(group => group.Key, group => group.First().Status.ToString());
}
