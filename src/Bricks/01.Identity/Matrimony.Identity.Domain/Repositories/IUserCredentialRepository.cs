using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.Domain.Repositories;

public interface IUserCredentialRepository
{
    UserCredential Add(UserCredential credential);

    Task<UserCredential?> FindByUserAsync(Guid userId, CancellationToken cancellationToken);
}
