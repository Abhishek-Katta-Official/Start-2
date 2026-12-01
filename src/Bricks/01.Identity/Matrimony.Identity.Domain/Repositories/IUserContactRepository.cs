using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;

namespace Matrimony.Identity.Domain.Repositories;

public interface IUserContactRepository
{
    UserContact Add(UserContact contact);

    Task<UserContact?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<UserContact?> FindActiveAsync(ContactType type, string normalizedValue, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserContact>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);
}
