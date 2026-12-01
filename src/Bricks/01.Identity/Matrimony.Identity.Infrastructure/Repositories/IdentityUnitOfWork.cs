using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Persistence;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class IdentityUnitOfWork(IdentityDbContext context) : IIdentityUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
