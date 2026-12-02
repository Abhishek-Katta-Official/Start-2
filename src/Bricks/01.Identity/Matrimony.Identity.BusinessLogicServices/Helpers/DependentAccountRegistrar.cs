using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class DependentAccountRegistrar(IUserAccountRepository users, RoleGranter roles)
{
    public const int MaximumDependentsPerManager = 10;

    public async Task<UserAccount> CreateUnclaimedAsync(Guid managerUserId, string displayName, CancellationToken cancellationToken)
    {
        await EnsureAllowedAsync(managerUserId, displayName, cancellationToken);
        var user = users.Add(UserAccount.RegisterPending(displayName, null, null));
        user.Apply(AccountAction.Activate, "Unclaimed family-managed account");
        await roles.GrantAsync(user, RoleCatalogue.Member, AccessScope.Platform with { Type = RoleScope.User }, managerUserId, null, cancellationToken);
        return user;
    }

    private async Task EnsureAllowedAsync(Guid managerUserId, string displayName, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(displayName)) throw new BusinessRuleException("identity.display_name_required", "Enter the name of the person you are registering.");
        if (await users.CountCreatedByAsync(managerUserId, cancellationToken) >= MaximumDependentsPerManager) throw new BusinessRuleException("identity.dependent_limit", "You have reached the number of family memberships you can create. Contact the bureau for help.");
    }
}
