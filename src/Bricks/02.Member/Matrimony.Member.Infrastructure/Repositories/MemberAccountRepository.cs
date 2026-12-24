using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Queries;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Infrastructure.Persistence;
using Matrimony.Member.Infrastructure.Repositories.Querying;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberAccountRepository(MemberDbContext context) : IMemberAccountRepository
{
    public MemberAccount Add(MemberAccount entity) => context.MemberAccounts.Add(entity).Entity;

    public Task<MemberAccount?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberAccounts.FirstOrDefaultAsync(member => member.Id == id, cancellationToken);

    public Task<MemberAccount?> FindByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        context.MemberAccounts.FirstOrDefaultAsync(member => member.UserId == userId, cancellationToken);

    public Task<MemberAccount?> FindByNumberAsync(string memberNumber, CancellationToken cancellationToken) =>
        context.MemberAccounts.FirstOrDefaultAsync(member => member.MemberNumber == MemberNumberFormatter.Normalize(memberNumber), cancellationToken);

    public Task<MemberAccount?> FindByPublicIdAsync(Guid publicId, CancellationToken cancellationToken) =>
        context.MemberAccounts.FirstOrDefaultAsync(member => member.PublicId == publicId, cancellationToken);

    public async Task<IReadOnlyList<MemberAccount>> ListAsync(CancellationToken cancellationToken) =>
        await context.MemberAccounts.AsNoTracking().OrderBy(member => member.CreatedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberAccount>> ListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        await context.MemberAccounts.Where(member => ids.Contains(member.Id)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberAccount>> ListByUsersAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        await context.MemberAccounts.AsNoTracking().Where(member => userIds.Contains(member.UserId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberAccount>> ListByMatchmakerAsync(Guid matchmakerId, CancellationToken cancellationToken) =>
        await context.MemberAccounts
            .AsNoTracking()
            .Where(member => member.MatchmakerId == matchmakerId)
            .OrderByDescending(member => member.UpdatedOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberAccount>> ListWithMatchmakerAsync(CancellationToken cancellationToken) =>
        await context.MemberAccounts
            .AsNoTracking()
            .Where(member => member.MatchmakerId != null && member.Status != MemberAccountStatus.Closed && member.Status != MemberAccountStatus.Merged)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, int>> CountOpenByBranchAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        await context.MemberAccounts
            .Where(member => member.BranchId != null && branchIds.Contains(member.BranchId.Value) && member.Status != MemberAccountStatus.Closed && member.Status != MemberAccountStatus.Merged)
            .GroupBy(member => member.BranchId!.Value)
            .ToDictionaryAsync(group => group.Key, group => group.Count(), cancellationToken);

    public async Task<MemberSearchResult> SearchAsync(MemberSearchCriteria criteria, CancellationToken cancellationToken)
    {
        var members = context.MemberAccounts.AsNoTracking().WithinScope(context, criteria.Scope).MatchingCriteria(context, criteria);
        var totalCount = await members.CountAsync(cancellationToken);
        var rows = await members.SortBy(criteria).Skip((criteria.Page - 1) * criteria.PageSize).Take(criteria.PageSize).ProjectToRows(context).ToListAsync(cancellationToken);
        return new MemberSearchResult(rows, totalCount);
    }
}
