using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberAccountRepository(MemberDbContext context) : IMemberAccountRepository
{
    public async Task AddAsync(MemberAccount entity, CancellationToken cancellationToken)
    {
        context.MemberAccounts.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<MemberAccount?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberAccounts.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MemberAccount>> ListAsync(CancellationToken cancellationToken) =>
        await context.MemberAccounts
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
