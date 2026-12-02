namespace Matrimony.Profile.Domain.Rules;

public static class ProfilePermissions
{
    public const string View = "PROFILE.VIEW";
    public const string Create = "PROFILE.CREATE";
    public const string Update = "PROFILE.UPDATE";
    public const string Delete = "PROFILE.DELETE";
    public const string Publish = "PROFILE.PUBLISH";
    public const string Unpublish = "PROFILE.UNPUBLISH";
    public const string Archive = "PROFILE.ARCHIVE";
    public const string Restore = "PROFILE.RESTORE";
    public const string Preview = "PROFILE.PREVIEW";
    public const string HistoryView = "PROFILE.HISTORY.VIEW";
    public const string VersionRestore = "PROFILE.VERSION.RESTORE";
    public const string MediaView = "PROFILE.MEDIA.VIEW";
    public const string MediaUpload = "PROFILE.MEDIA.UPLOAD";
    public const string MediaDelete = "PROFILE.MEDIA.DELETE";
    public const string MediaModerate = "PROFILE.MEDIA.MODERATE";
    public const string DocumentView = "PROFILE.DOCUMENT.VIEW";
    public const string DocumentUpload = "PROFILE.DOCUMENT.UPLOAD";
    public const string DocumentModerate = "PROFILE.DOCUMENT.MODERATE";
    public const string ConfigView = "PROFILE.CONFIG.VIEW";
    public const string ConfigManage = "PROFILE.CONFIG.MANAGE";
    public const string Review = "PROFILE.REVIEW.APPROVE";
    public const string SensitiveFieldView = "PROFILE.FIELD.SENSITIVE.VIEW";
}
