using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class AccountRegistrar(IUserAccountRepository users, IUserContactRepository contacts, RoleGranter roles, TimeProvider timeProvider)
{
    public async Task<(UserAccount User, UserContact Contact)> CreatePendingAsync(string? displayName, NormalizedContact contact, CancellationToken cancellationToken)
    {
        await EnsureAvailableAsync(contact, cancellationToken);
        var user = users.Add(UserAccount.RegisterPending(displayName, null, null));
        var created = contacts.Add(UserContact.Add(user.Id, contact.Type, contact.Value, contact.Value, true));
        await roles.GrantAsync(user, RoleCatalogue.Member, AccessScope.Platform with { Type = Domain.Enums.RoleScope.User }, null, null, cancellationToken);
        return (user, created);
    }

    public async Task<UserAccount> CreateVerifiedAsync(NormalizedContact contact, string? displayName, CancellationToken cancellationToken)
    {
        var user = users.Add(UserAccount.RegisterPending(displayName, null, null));
        user.Apply(Domain.Enums.AccountAction.Activate, null);
        user.MarkContactVerified(contact.Type, contact.Value);
        contacts.Add(UserContact.AddVerified(user.Id, contact.Type, contact.Value, timeProvider.GetUtcNow()));
        await roles.GrantAsync(user, RoleCatalogue.Member, AccessScope.Platform with { Type = Domain.Enums.RoleScope.User }, null, null, cancellationToken);
        return user;
    }

    public async Task EnsureAvailableAsync(NormalizedContact contact, CancellationToken cancellationToken)
    {
        if (await contacts.FindActiveAsync(contact.Type, contact.Value, cancellationToken) is not null)
        {
            throw new BusinessRuleException("identity.identifier_unavailable", "This email or phone can’t be used to register. Sign in or reset your password instead.");
        }
    }
}
