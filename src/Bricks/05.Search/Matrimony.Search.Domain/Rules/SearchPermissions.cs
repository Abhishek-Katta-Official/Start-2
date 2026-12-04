namespace Matrimony.Search.Domain.Rules;

public static class SearchPermissions
{
    public const string Basic = "SEARCH.BASIC";
    public const string Advanced = "SEARCH.ADVANCED";
    public const string Preference = "SEARCH.PREFERENCE";
    public const string ViewResults = "SEARCH.VIEW_RESULTS";
    public const string SavedCreate = "SEARCH.SAVED.CREATE";
    public const string SavedView = "SEARCH.SAVED.VIEW";
    public const string SavedUpdate = "SEARCH.SAVED.UPDATE";
    public const string SavedDelete = "SEARCH.SAVED.DELETE";
    public const string HistoryView = "SEARCH.HISTORY.VIEW";
    public const string HistoryDelete = "SEARCH.HISTORY.DELETE";
    public const string AlertManage = "SEARCH.ALERT.MANAGE";
    public const string ConfigView = "SEARCH.CONFIG.VIEW";
    public const string ConfigManage = "SEARCH.CONFIG.MANAGE";
    public const string ConfigPublish = "SEARCH.CONFIG.PUBLISH";
    public const string IndexRebuild = "SEARCH.INDEX.REBUILD";
    public const string AuditView = "SEARCH.AUDIT.VIEW";
    public const string MatchmakerExecute = "SEARCH.MATCHMAKER.EXECUTE";
    public const string TenantExecute = "SEARCH.TENANT.EXECUTE";
}
