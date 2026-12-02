namespace Matrimony.SharedKernel.Members;

public static class MemberEventTypes
{
    public const string MemberCreated = "MemberCreated";
    public const string MemberActivated = "MemberActivated";
    public const string MemberSuspended = "MemberSuspended";
    public const string MemberReactivated = "MemberReactivated";
    public const string MemberInactivated = "MemberInactivated";
    public const string MemberClosed = "MemberClosed";
    public const string MemberUserLinked = "MemberUserLinked";
    public const string MemberUserUnlinked = "MemberUserUnlinked";
    public const string MemberTenantAssociated = "MemberTenantAssociated";
    public const string MemberTenantTransferred = "MemberTenantTransferred";
    public const string MemberBranchTransferred = "MemberBranchTransferred";
    public const string MemberAccessGranted = "MemberAccessGranted";
    public const string MemberAccessRevoked = "MemberAccessRevoked";
    public const string MemberMerged = "MemberMerged";
    public const string MemberDeletionRequested = "MemberDeletionRequested";
}
