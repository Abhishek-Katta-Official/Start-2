using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberAccountRepository(MemberDbContext context) : IMemberAccountRepository
{
    public MemberAccount Add(MemberAccount entity) => context.MemberAccounts.Add(entity).Entity;

    public Task<MemberAccount?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberAccounts.FirstOrDefaultAsync(member => member.Id == id, cancellationToken);

    public Task<MemberAccount?> FindByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        context.MemberAccounts.FirstOrDefaultAsync(member => member.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<MemberAccount>> ListAsync(CancellationToken cancellationToken) =>
        await context.MemberAccounts.AsNoTracking().OrderBy(member => member.CreatedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberAccount>> ListByMatchmakerAsync(Guid matchmakerId, CancellationToken cancellationToken) =>
        await context.MemberAccounts
            .AsNoTracking()
            .Where(member => member.MatchmakerId == matchmakerId)
            .OrderByDescending(member => member.UpdatedOn)
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
