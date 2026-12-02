using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;
using static Matrimony.Member.Domain.Rules.MemberPermissions;

namespace Matrimony.Member.Domain.Rules;

public static class MemberOperationPolicy
{
    private static readonly IReadOnlyDictionary<MemberOperation, OperationRule> Rules = new Dictionary<MemberOperation, OperationRule>
    {
        [MemberOperation.View] = new(View, MemberAccessScope.Membership),
        [MemberOperation.Update] = new(Update, null),
        [MemberOperation.Activate] = new(Activate, null),
        [MemberOperation.Suspend] = new(Suspend, null),
        [MemberOperation.Reactivate] = new(Reactivate, MemberAccessScope.Membership),
        [MemberOperation.Inactivate] = new(Inactivate, MemberAccessScope.Membership),
        [MemberOperation.Close] = new(Close, null),
        [MemberOperation.ViewHistory] = new(HistoryView, MemberAccessScope.Membership),
        [MemberOperation.ViewUsers] = new(UserView, MemberAccessScope.Membership),
        [MemberOperation.LinkUser] = new(UserLink, MemberAccessScope.Membership),
        [MemberOperation.RevokeUser] = new(UserRevoke, MemberAccessScope.Membership),
        [MemberOperation.GrantAccess] = new(AccessGrant, MemberAccessScope.Membership),
        [MemberOperation.RevokeAccess] = new(AccessRevoke, MemberAccessScope.Membership),
        [MemberOperation.ViewTenants] = new(TenantView, MemberAccessScope.Membership),
        [MemberOperation.TransferTenant] = new(TenantTransfer, null),
        [MemberOperation.AssignBranch] = new(BranchAssign, null),
        [MemberOperation.TransferBranch] = new(BranchTransfer, null),
        [MemberOperation.Merge] = new(Merge, null),
        [MemberOperation.RequestDeletion] = new(DeleteRequest, MemberAccessScope.Membership),
        [MemberOperation.ReviewDeletion] = new(DeleteReview, null),
        [MemberOperation.ViewConsents] = new(ConsentView, MemberAccessScope.Membership),
        [MemberOperation.ManageConsents] = new(ConsentManage, MemberAccessScope.Membership),
        [MemberOperation.ManageTags] = new(TagManage, null),
        [MemberOperation.ManageRelationships] = new(Update, MemberAccessScope.Membership),
        [MemberOperation.LiftSuspension] = new(Reactivate, null),
    };

    public static OperationRule For(MemberOperation operation) => Rules[operation];

    public static MemberOperation ForLifecycle(LifecycleAction action, MemberAccountStatus from) => action switch
    {
        LifecycleAction.Activate or LifecycleAction.MarkIncomplete => MemberOperation.Activate,
        LifecycleAction.Suspend => MemberOperation.Suspend,
        LifecycleAction.Reactivate when from == MemberAccountStatus.Suspended => MemberOperation.LiftSuspension,
        LifecycleAction.Reactivate => MemberOperation.Reactivate,
        LifecycleAction.Inactivate => MemberOperation.Inactivate,
        LifecycleAction.RequestClosure or LifecycleAction.RequestDeletion => MemberOperation.RequestDeletion,
        _ => MemberOperation.Close
    };
}
