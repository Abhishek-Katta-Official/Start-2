using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.Domain.Rules;

public static class MemberStatusEvents
{
    public static string? EventFor(MemberAccountStatus from, MemberAccountStatus to) => to switch
    {
        MemberAccountStatus.Active when from is MemberAccountStatus.Suspended or MemberAccountStatus.Inactive => MemberEventTypes.MemberReactivated,
        MemberAccountStatus.Active when from is MemberAccountStatus.Pending or MemberAccountStatus.Incomplete => MemberEventTypes.MemberActivated,
        MemberAccountStatus.Suspended => MemberEventTypes.MemberSuspended,
        MemberAccountStatus.Inactive => MemberEventTypes.MemberInactivated,
        MemberAccountStatus.Closed => MemberEventTypes.MemberClosed,
        MemberAccountStatus.DeletionRequested => MemberEventTypes.MemberDeletionRequested,
        MemberAccountStatus.Merged => MemberEventTypes.MemberMerged,
        _ => null
    };
}
