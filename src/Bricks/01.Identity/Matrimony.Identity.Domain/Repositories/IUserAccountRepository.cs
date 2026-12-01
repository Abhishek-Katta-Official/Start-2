using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.Domain.Repositories;

public interface IUserAccountRepository
{
    UserAccount Add(UserAccount entity);

    Task<UserAccount?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<UserAccount?> FindByPhoneAsync(string phoneNumber, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
