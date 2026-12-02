using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;
using static Matrimony.Member.Domain.Enums.MemberAccountStatus;

namespace Matrimony.Member.Domain.Rules;

public static class MemberLifecycle
{
    public static readonly IReadOnlyDictionary<LifecycleAction, LifecycleTransition> Transitions = new Dictionary<LifecycleAction, LifecycleTransition>
    {
        [LifecycleAction.Activate] = new(new HashSet<MemberAccountStatus> { Pending, Incomplete }, Active),
        [LifecycleAction.MarkIncomplete] = new(new HashSet<MemberAccountStatus> { Pending }, Incomplete),
        [LifecycleAction.Suspend] = new(new HashSet<MemberAccountStatus> { Active }, Suspended),
        [LifecycleAction.Reactivate] = new(new HashSet<MemberAccountStatus> { Suspended, Inactive }, Active),
        [LifecycleAction.Inactivate] = new(new HashSet<MemberAccountStatus> { Active }, Inactive),
        [LifecycleAction.RequestClosure] = new(new HashSet<MemberAccountStatus> { Active, Inactive }, ClosureRequested),
        [LifecycleAction.RequestDeletion] = new(new HashSet<MemberAccountStatus> { Active, Inactive }, DeletionRequested),
        [LifecycleAction.Close] = new(new HashSet<MemberAccountStatus> { ClosureRequested, DeletionRequested }, Closed),
        [LifecycleAction.RestoreActive] = new(new HashSet<MemberAccountStatus> { ClosureRequested, DeletionRequested }, Active),
    };

    public static bool IsTerminal(MemberAccountStatus status) => status is Closed or Merged;

    public static bool CanMerge(MemberAccountStatus status) => !IsTerminal(status) && status is not ClosureRequested and not DeletionRequested;

    public static bool CanTransition(MemberAccountStatus from, LifecycleAction action) => Transitions[action].From.Contains(from);

    public static MemberAccountStatus Resolve(MemberAccountStatus from, LifecycleAction action) =>
        CanTransition(from, action) ? Transitions[action].To : throw MemberErrors.InvalidTransition(from, action);

    public static IReadOnlyList<LifecycleAction> AvailableActions(MemberAccountStatus from) =>
        Transitions.Where(pair => pair.Value.From.Contains(from)).Select(pair => pair.Key).ToList();
}
