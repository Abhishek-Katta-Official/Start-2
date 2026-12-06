namespace Matrimony.Subscription.Domain.Rules;

public static class SubscriptionPermissions
{
    public const string CatalogView = "SUBSCRIPTION.CATALOG.VIEW";
    public const string Create = "SUBSCRIPTION.CREATE";
    public const string ViewOwn = "SUBSCRIPTION.VIEW.OWN";
    public const string ViewTenant = "SUBSCRIPTION.VIEW.TENANT";
    public const string Cancel = "SUBSCRIPTION.CANCEL";
    public const string Upgrade = "SUBSCRIPTION.UPGRADE";
    public const string Downgrade = "SUBSCRIPTION.DOWNGRADE";
    public const string Pause = "SUBSCRIPTION.PAUSE";
    public const string Resume = "SUBSCRIPTION.RESUME";
    public const string UsageView = "SUBSCRIPTION.USAGE.VIEW";
    public const string PlanManage = "SUBSCRIPTION.PLAN.MANAGE";
    public const string PlanPublish = "SUBSCRIPTION.PLAN.PUBLISH";
    public const string PromotionManage = "SUBSCRIPTION.PROMOTION.MANAGE";
    public const string AdminView = "SUBSCRIPTION.ADMIN.VIEW";
    public const string AdminManage = "SUBSCRIPTION.ADMIN.MANAGE";
    public const string AuditView = "SUBSCRIPTION.AUDIT.VIEW";
}
