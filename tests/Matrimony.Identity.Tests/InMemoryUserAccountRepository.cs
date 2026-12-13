using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Queries;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;

namespace Matrimony.Identity.Tests;

public sealed class InMemoryUserAccountRepository(params UserAccount[] accounts) : IUserAccountRepository
{
    public IReadOnlyCollection<Guid>? LastRequestedIds { get; private set; }

    public UserAccount Add(UserAccount entity) => throw new NotSupportedException();

    public Task<UserAccount?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(accounts.FirstOrDefault(user => user.Id == id));

    public Task<UserAccount?> FindByPhoneAsync(string phoneNumber, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<UserAccount>>(accounts);

    public Task<UserSearchResult> SearchAsync(UserSearchCriteria criteria, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyDictionary<Guid, DateTimeOffset>> ListMemberLastActiveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        LastRequestedIds = userIds;
        var active = accounts.Where(UserActivityRules.HasMemberActivity().Compile()).Where(user => userIds.Contains(user.Id));
        return Task.FromResult<IReadOnlyDictionary<Guid, DateTimeOffset>>(active.ToDictionary(user => user.Id, user => user.LastActiveOn!.Value));
    }

    public Task<IReadOnlyList<Guid>> ListMembersActiveSinceAsync(DateTimeOffset since, int limit, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(accounts.Where(UserActivityRules.IsMemberActiveSince(since).Compile()).OrderBy(user => user.LastActiveOn).ThenBy(user => user.Id).Take(limit).Select(user => user.Id).ToList());

    public Task<IReadOnlyDictionary<Guid, string>> ListDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        LastRequestedIds = userIds;
        var named = accounts.Where(UserDisplayNameRules.HasDisplayName().Compile()).Where(user => userIds.Contains(user.Id));
        return Task.FromResult<IReadOnlyDictionary<Guid, string>>(named.ToDictionary(user => user.Id, user => user.DisplayName!));
    }

    public Task<int> CountCreatedByAsync(Guid creatorUserId, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
