using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchMemberEventSubscriber(TransferSettler settler) : IMemberEventSubscriber
{
    public Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken) => memberEvent.EventType switch
    {
        MemberEventTypes.MemberBranchTransferred or MemberEventTypes.MemberTenantTransferred or MemberEventTypes.MemberClosed or MemberEventTypes.MemberMerged => settler.SettleAsync(memberEvent.MemberUserId, cancellationToken),
        MemberEventTypes.MemberDeletionRequested => settler.ForgetAsync(memberEvent.MemberUserId, cancellationToken),
        _ => Task.CompletedTask
    };
}
