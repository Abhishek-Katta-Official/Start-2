namespace Matrimony.Identity.Domain.Catalogue;

public static class PermissionCodes
{
    public const string UserView = "IDENTITY.USER.VIEW";
    public const string UserCreate = "IDENTITY.USER.CREATE";
    public const string UserUpdate = "IDENTITY.USER.UPDATE";
    public const string UserSuspend = "IDENTITY.USER.SUSPEND";
    public const string UserReactivate = "IDENTITY.USER.REACTIVATE";
    public const string UserUnlock = "IDENTITY.USER.UNLOCK";
    public const string UserDeactivate = "IDENTITY.USER.DEACTIVATE";
    public const string RoleView = "IDENTITY.ROLE.VIEW";
    public const string RoleCreate = "IDENTITY.ROLE.CREATE";
    public const string RoleUpdate = "IDENTITY.ROLE.UPDATE";
    public const string RoleAssign = "IDENTITY.ROLE.ASSIGN";
    public const string PermissionView = "IDENTITY.PERMISSION.VIEW";
    public const string PermissionAssign = "IDENTITY.PERMISSION.ASSIGN";
    public const string SessionViewSelf = "IDENTITY.SESSION.VIEW_SELF";
    public const string SessionRevokeSelf = "IDENTITY.SESSION.REVOKE_SELF";
    public const string SessionViewAny = "IDENTITY.SESSION.VIEW_ANY";
    public const string SessionRevokeAny = "IDENTITY.SESSION.REVOKE_ANY";
    public const string TenantAccessManage = "IDENTITY.TENANT_ACCESS.MANAGE";
}
