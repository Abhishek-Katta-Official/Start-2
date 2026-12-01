using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Rules;

public static class AccountStatusRules
{
    private static readonly Dictionary<AccountAction, (UserAccountStatus[] From, UserAccountStatus To)> Transitions = new()
    {
        [AccountAction.Activate] = ([UserAccountStatus.Registered], UserAccountStatus.Active),
        [AccountAction.Lock] = ([UserAccountStatus.Active], UserAccountStatus.Locked),
        [AccountAction.Unlock] = ([UserAccountStatus.Locked], UserAccountStatus.Active),
        [AccountAction.Suspend] = ([UserAccountStatus.Registered, UserAccountStatus.Active, UserAccountStatus.Locked], UserAccountStatus.Suspended),
        [AccountAction.Reactivate] = ([UserAccountStatus.Suspended, UserAccountStatus.Deactivated], UserAccountStatus.Active),
        [AccountAction.Deactivate] = ([UserAccountStatus.Registered, UserAccountStatus.Active, UserAccountStatus.Locked, UserAccountStatus.Suspended], UserAccountStatus.Deactivated),
        [AccountAction.RequestDeletion] = ([UserAccountStatus.Active, UserAccountStatus.Deactivated, UserAccountStatus.Suspended], UserAccountStatus.PendingDeletion),
    };

    public static UserAccountStatus Apply(UserAccountStatus current, AccountAction action)
    {
        var (from, to) = Transitions[action];
        return from.Contains(current)
            ? to
            : throw new BusinessRuleException("identity.invalid_transition", $"An account that is {current} can't be changed with {action}.");
    }

    public static bool CanAuthenticate(UserAccountStatus status) => status is UserAccountStatus.Active or UserAccountStatus.Registered;
}
