using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Queries;

namespace Matrimony.Identity.Domain.Repositories;

public interface IUserAccountRepository
{
    UserAccount Add(UserAccount entity);

    Task<UserAccount?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<UserAccount?> FindByPhoneAsync(string phoneNumber, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken);

    Task<UserSearchResult> SearchAsync(UserSearchCriteria criteria, CancellationToken cancellationToken);

    Task<int> CountCreatedByAsync(Guid creatorUserId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
