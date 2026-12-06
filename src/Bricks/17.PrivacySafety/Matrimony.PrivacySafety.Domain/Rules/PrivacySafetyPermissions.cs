namespace Matrimony.PrivacySafety.Domain.Rules;

public static class PrivacySafetyPermissions
{
    public const string PreferencesView = "PRIVACY.PREFERENCES.VIEW";
    public const string PreferencesUpdate = "PRIVACY.PREFERENCES.UPDATE";
    public const string ConsentView = "PRIVACY.CONSENT.VIEW";
    public const string ConsentGrant = "PRIVACY.CONSENT.GRANT";
    public const string ConsentWithdraw = "PRIVACY.CONSENT.WITHDRAW";
    public const string BlockCreate = "PRIVACY.BLOCK.CREATE";
    public const string BlockViewOwn = "PRIVACY.BLOCK.VIEW.OWN";
    public const string BlockRevoke = "PRIVACY.BLOCK.REVOKE";
    public const string ReportCreate = "SAFETY.REPORT.CREATE";
    public const string ReportViewOwn = "SAFETY.REPORT.VIEW.OWN";
    public const string ModerationView = "SAFETY.MODERATION.VIEW";
    public const string ModerationAssign = "SAFETY.MODERATION.ASSIGN";
    public const string ModerationAction = "SAFETY.MODERATION.ACTION";
    public const string ModerationAppealReview = "SAFETY.MODERATION.APPEAL.REVIEW";
    public const string DataRequestCreate = "PRIVACY.DATA_REQUEST.CREATE";
    public const string DataRequestViewOwn = "PRIVACY.DATA_REQUEST.VIEW.OWN";
    public const string DataRequestProcess = "PRIVACY.DATA_REQUEST.PROCESS";
    public const string PolicyManage = "PRIVACY.POLICY.MANAGE";
    public const string RetentionManage = "PRIVACY.RETENTION.MANAGE";
    public const string IncidentManage = "PRIVACY.INCIDENT.MANAGE";
    public const string AuditView = "PRIVACY.AUDIT.VIEW";
}
