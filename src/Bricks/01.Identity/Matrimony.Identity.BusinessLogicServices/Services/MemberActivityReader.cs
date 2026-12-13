using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.SharedKernel.Activity;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class MemberActivityReader(IUserAccountRepository users) : IMemberActivityReader
{
    private static readonly IReadOnlyDictionary<Guid, DateTimeOffset> NoActivity = new Dictionary<Guid, DateTimeOffset>();

    public async Task<IReadOnlyDictionary<Guid, DateTimeOffset>> ListLastActiveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        userIds.Count == 0 ? NoActivity : await users.ListMemberLastActiveAsync(userIds.Distinct().ToList(), cancellationToken);

    public Task<IReadOnlyList<Guid>> ListActiveSinceAsync(DateTimeOffset since, CancellationToken cancellationToken) =>
        users.ListMembersActiveSinceAsync(since, UserActivityRules.ActiveMemberPageSize, cancellationToken);
}
