using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Values;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class UserAccountRegistrar(UserLookup lookup, AccountRegistrar registrar)
{
    public async Task<(UserAccount User, bool IsNewUser)> FindOrRegisterByPhoneAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        var (existing, _) = await lookup.FindByContactAsync(new NormalizedContact(ContactType.Phone, phoneNumber), cancellationToken);
        return existing is not null
            ? (existing, false)
            : (await registrar.CreateVerifiedAsync(new NormalizedContact(ContactType.Phone, phoneNumber), null, cancellationToken), true);
    }
}
