using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Domain.Rules;

public static class TenantPermissions
{
    public const string Create = "TENANT.CREATE";
    public const string ViewPlatform = "TENANT.VIEW.PLATFORM";
    public const string ViewOwn = "TENANT.VIEW.OWN";
    public const string Update = "TENANT.UPDATE";
    public const string Activate = "TENANT.ACTIVATE";
    public const string Suspend = "TENANT.SUSPEND";
    public const string Reactivate = "TENANT.REACTIVATE";
    public const string Close = "TENANT.CLOSE";
    public const string UserView = "TENANT.USER.VIEW";
    public const string UserInvite = "TENANT.USER.INVITE";
    public const string UserManage = "TENANT.USER.MANAGE";
    public const string AuditView = "TENANT.AUDIT.VIEW";

    public static string ForAction(TenantLifecycleAction action) => action switch
    {
        TenantLifecycleAction.Activate => Activate,
        TenantLifecycleAction.Suspend => Suspend,
        TenantLifecycleAction.Reactivate => Reactivate,
        _ => Close
    };
}
