using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Values;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class UserLookup(IUserContactRepository contacts, IUserAccountRepository users)
{
    public async Task<(UserAccount? User, UserContact? Contact)> FindByContactAsync(NormalizedContact contact, CancellationToken cancellationToken)
    {
        var found = await contacts.FindActiveAsync(contact.Type, contact.Value, cancellationToken);
        return found is null ? (null, null) : (await users.FindAsync(found.UserId, cancellationToken), found);
    }

    public async Task<UserAccount> RequireAsync(Guid userId, CancellationToken cancellationToken) =>
        await users.FindAsync(userId, cancellationToken) ?? throw Domain.Rules.IdentityErrors.NotFound("user");
}
