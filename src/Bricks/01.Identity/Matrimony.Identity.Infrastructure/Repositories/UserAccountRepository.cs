using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Persistence;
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

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
