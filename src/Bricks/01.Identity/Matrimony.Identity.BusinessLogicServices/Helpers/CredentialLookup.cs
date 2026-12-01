using Matrimony.Identity.Domain.Repositories;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class CredentialLookup(IUserCredentialRepository credentials)
{
    public async Task<bool> HasPasswordAsync(Guid userId, CancellationToken cancellationToken) =>
        await credentials.FindByUserAsync(userId, cancellationToken) is not null;
}
