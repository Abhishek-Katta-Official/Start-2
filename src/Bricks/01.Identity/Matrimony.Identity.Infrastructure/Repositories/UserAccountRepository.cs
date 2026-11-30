using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class UserAccountRepository(IdentityDbContext context) : IUserAccountRepository
{
    public async Task AddAsync(UserAccount entity, CancellationToken cancellationToken)
    {
        context.UserAccounts.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<UserAccount?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.UserAccounts.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken) =>
        await context.UserAccounts
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
