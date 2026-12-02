namespace Matrimony.Member.Domain.Rules;

public static class MemberPermissions
{
    public const string View = "MEMBER.VIEW";
    public const string Create = "MEMBER.CREATE";
    public const string Update = "MEMBER.UPDATE";
    public const string Activate = "MEMBER.ACTIVATE";
    public const string Suspend = "MEMBER.SUSPEND";
    public const string Reactivate = "MEMBER.REACTIVATE";
    public const string Inactivate = "MEMBER.INACTIVATE";
    public const string Close = "MEMBER.CLOSE";
    public const string HistoryView = "MEMBER.HISTORY.VIEW";
    public const string UserView = "MEMBER.USER.VIEW";
    public const string UserLink = "MEMBER.USER.LINK";
    public const string UserRevoke = "MEMBER.USER.REVOKE";
    public const string AccessGrant = "MEMBER.ACCESS.GRANT";
    public const string AccessRevoke = "MEMBER.ACCESS.REVOKE";
    public const string TenantView = "MEMBER.TENANT.VIEW";
    public const string TenantTransfer = "MEMBER.TENANT.TRANSFER";
    public const string BranchAssign = "MEMBER.BRANCH.ASSIGN";
    public const string BranchTransfer = "MEMBER.BRANCH.TRANSFER";
    public const string Merge = "MEMBER.MERGE";
    public const string DeleteRequest = "MEMBER.DELETE.REQUEST";
    public const string DeleteReview = "MEMBER.DELETE.REVIEW";
    public const string ConsentView = "MEMBER.CONSENT.VIEW";
    public const string ConsentManage = "MEMBER.CONSENT.MANAGE";
    public const string TagManage = "MEMBER.TAG.MANAGE";
    public const string SourceManage = "MEMBER.SOURCE.MANAGE";
    public const string ConfigManage = "MEMBER.CONFIG.MANAGE";
}
