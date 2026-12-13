using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Queries;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.Infrastructure.Persistence;
using Matrimony.Identity.Infrastructure.Repositories.Querying;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class UserAccountRepository(IdentityDbContext context) : IUserAccountRepository
{
    public UserAccount Add(UserAccount entity) => context.UserAccounts.Add(entity).Entity;

    public Task<UserAccount?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.UserAccounts.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<UserAccount?> FindByPhoneAsync(string phoneNumber, CancellationToken cancellationToken) =>
        context.UserAccounts.FirstOrDefaultAsync(user => user.PhoneNumber == phoneNumber, cancellationToken);

    public async Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken) =>
        await context.UserAccounts.AsNoTracking().OrderBy(user => user.CreatedOn).ToListAsync(cancellationToken);

    public async Task<UserSearchResult> SearchAsync(UserSearchCriteria criteria, CancellationToken cancellationToken)
    {
        var query = context.UserAccounts.AsNoTracking().ApplyCriteria(criteria);
        var total = await query.CountAsync(cancellationToken);
        var users = await query.OrderBy(user => user.CreatedOn).Skip((criteria.Page - 1) * criteria.PageSize).Take(criteria.PageSize).ToListAsync(cancellationToken);
        return new UserSearchResult(users, total);
    }

    public async Task<IReadOnlyDictionary<Guid, DateTimeOffset>> ListMemberLastActiveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        await context.UserAccounts.AsNoTracking()
            .Where(UserActivityRules.HasMemberActivity())
            .Where(user => userIds.Contains(user.Id))
            .Select(user => new { user.Id, LastActiveOn = user.LastActiveOn!.Value })
            .ToDictionaryAsync(user => user.Id, user => user.LastActiveOn, cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListMembersActiveSinceAsync(DateTimeOffset since, int limit, CancellationToken cancellationToken) =>
        await context.UserAccounts.AsNoTracking()
            .Where(UserActivityRules.IsMemberActiveSince(since))
            .OrderBy(user => user.LastActiveOn)
            .ThenBy(user => user.Id)
            .Take(limit)
            .Select(user => user.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, string>> ListDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        await context.UserAccounts.AsNoTracking()
            .Where(UserDisplayNameRules.HasDisplayName())
            .Where(user => userIds.Contains(user.Id))
            .Select(user => new { user.Id, DisplayName = user.DisplayName! })
            .ToDictionaryAsync(user => user.Id, user => user.DisplayName, cancellationToken);

    public Task<int> CountCreatedByAsync(Guid creatorUserId, CancellationToken cancellationToken) =>
        context.UserAccounts.CountAsync(user => user.CreatedBy == creatorUserId.ToString(), cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
