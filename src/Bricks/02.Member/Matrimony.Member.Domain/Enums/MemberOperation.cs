namespace Matrimony.Member.Domain.Enums;

public enum MemberOperation
{
    View,
    Update,
    Activate,
    Suspend,
    Reactivate,
    Inactivate,
    Close,
    ViewHistory,
    ViewUsers,
    LinkUser,
    RevokeUser,
    GrantAccess,
    RevokeAccess,
    ViewTenants,
    TransferTenant,
    AssignBranch,
    TransferBranch,
    Merge,
    RequestDeletion,
    ReviewDeletion,
    ViewConsents,
    ManageConsents,
    ManageTags,
    ManageRelationships,
    LiftSuspension
}
