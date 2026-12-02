using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Rules;

public static class LegacyStatusMapping
{
    public static LifecycleAction ActionTowards(MemberAccountStatus from, MemberAccountStatus to) => (from, to) switch
    {
        (MemberAccountStatus.Pending or MemberAccountStatus.Incomplete, MemberAccountStatus.Active) => LifecycleAction.Activate,
        (MemberAccountStatus.Suspended or MemberAccountStatus.Inactive, MemberAccountStatus.Active) => LifecycleAction.Reactivate,
        (MemberAccountStatus.ClosureRequested or MemberAccountStatus.DeletionRequested, MemberAccountStatus.Active) => LifecycleAction.RestoreActive,
        (_, MemberAccountStatus.Inactive) => LifecycleAction.Inactivate,
        (_, MemberAccountStatus.Suspended) => LifecycleAction.Suspend,
        (_, MemberAccountStatus.Incomplete) => LifecycleAction.MarkIncomplete,
        _ => throw MemberErrors.InvalidTransition(from, LifecycleAction.Close)
    };
}
