using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.Domain.Repositories;

public interface IUserAccountRepository
{
    Task AddAsync(UserAccount entity, CancellationToken cancellationToken);

    Task<UserAccount?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken);
}
