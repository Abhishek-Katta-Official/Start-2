using Matrimony.Identity.Domain.Enums;
using static Matrimony.Identity.Domain.Catalogue.PermissionCodes;

namespace Matrimony.Identity.Domain.Catalogue;

public static class RoleCatalogue
{
    public const string PlatformSuperAdmin = "PLATFORM_SUPER_ADMIN";
    public const string PlatformSupport = "PLATFORM_SUPPORT";
    public const string TenantAdmin = "TENANT_ADMIN";
    public const string BranchAdmin = "BRANCH_ADMIN";
    public const string Matchmaker = "MATCHMAKER";
    public const string BranchStaff = "BRANCH_STAFF";
    public const string Member = "MEMBER";

    private static readonly string[] Self = [SessionViewSelf, SessionRevokeSelf];

    private static readonly string[] InterestAssistance =
    [
        "INTEREST.VIEW.SENT", "INTEREST.VIEW.RECEIVED", "INTEREST.VIEW.DETAIL", "INTEREST.HISTORY.VIEW", "INTEREST.CONNECTION.VIEW", "INTEREST.CONNECTION.CLOSE",
        "INTEREST.MATCHMAKER.SEND", "INTEREST.MATCHMAKER.MANAGE"
    ];

    private static readonly string[] InterestSelf =
    [
        "INTEREST.VIEW.SENT", "INTEREST.VIEW.RECEIVED", "INTEREST.VIEW.DETAIL", "INTEREST.SEND", "INTEREST.ACCEPT", "INTEREST.DECLINE", "INTEREST.WITHDRAW",
        "INTEREST.REQUEST_INFORMATION", "INTEREST.RESPOND_INFORMATION", "INTEREST.REMIND", "INTEREST.CONNECTION.VIEW", "INTEREST.CONNECTION.CLOSE", "INTEREST.HISTORY.VIEW"
    ];

    private static readonly string[] MemberWork =
    [
        "MEMBER.PROFILE.VIEW", "MEMBER.PROFILE.UPDATE", "MEMBER.RECORD.REGISTER", "MEMBER.VIEW", "MEMBER.CREATE", "MEMBER.UPDATE", "MEMBER.ACTIVATE",
        "MEMBER.HISTORY.VIEW", "MEMBER.USER.VIEW", "MEMBER.USER.LINK", "MEMBER.TENANT.VIEW", "MEMBER.BRANCH.ASSIGN", "MEMBER.DELETE.REQUEST",
        "MEMBER.CONSENT.VIEW", "MEMBER.CONSENT.MANAGE", "MEMBER.ACCESS.GRANT", "MEMBER.ACCESS.REVOKE",
        "PROFILE.VIEW", "PROFILE.CREATE", "PROFILE.UPDATE", "PROFILE.PREVIEW", "PROFILE.HISTORY.VIEW", "PROFILE.MEDIA.VIEW", "PROFILE.MEDIA.UPLOAD", "PROFILE.MEDIA.DELETE", "PROFILE.DOCUMENT.UPLOAD",
        "ONBOARDING.CASE.VIEW", "ONBOARDING.CASE.MANAGE",
        "PREFERENCE.VIEW", "PREFERENCE.CREATE", "PREFERENCE.UPDATE", "PREFERENCE.ACTIVATE", "PREFERENCE.PAUSE", "PREFERENCE.HISTORY.VIEW", "PREFERENCE.TEMPLATE.VIEW",
        "PREFERENCE.MATCHMAKER.VIEW", "PREFERENCE.MATCHMAKER.EDIT", "PREFERENCE.OVERRIDE.REQUEST",
        "SEARCH.BASIC", "SEARCH.ADVANCED", "SEARCH.PREFERENCE", "SEARCH.VIEW_RESULTS", "SEARCH.SAVED.CREATE", "SEARCH.SAVED.VIEW", "SEARCH.SAVED.UPDATE", "SEARCH.SAVED.DELETE",
        "SEARCH.HISTORY.VIEW", "SEARCH.ALERT.MANAGE", "SEARCH.MATCHMAKER.EXECUTE", "SEARCH.TENANT.EXECUTE",
        "PRIVACY.CONSENT.VIEW", "PRIVACY.CONSENT.GRANT",
        "VERIFICATION.TYPE.VIEW", "VERIFICATION.CASE.CREATE", "VERIFICATION.EVIDENCE.UPLOAD", "VERIFICATION.CASE.WITHDRAW"
    ];

    private static readonly string[] MemberSupervision =
    [
        "MEMBER.SUSPEND", "MEMBER.REACTIVATE", "MEMBER.INACTIVATE", "MEMBER.CLOSE", "MEMBER.USER.REVOKE", "MEMBER.BRANCH.TRANSFER", "MEMBER.TAG.MANAGE", "MEMBER.DELETE.REVIEW",
        "PROFILE.ARCHIVE", "PROFILE.RESTORE", "PROFILE.VERSION.RESTORE", "PROFILE.DOCUMENT.VIEW", "PROFILE.FIELD.SENSITIVE.VIEW", "ONBOARDING.CASE.OVERRIDE",
        "PREFERENCE.ARCHIVE", "PREFERENCE.VERSION.RESTORE", "PREFERENCE.SENSITIVE.VIEW", "PREFERENCE.DELETE",
        "SEARCH.HISTORY.DELETE", "SEARCH.AUDIT.VIEW", "SEARCH.CONFIG.VIEW",
        "INTEREST.CANCEL", "INTEREST.MODERATION.VIEW", "INTEREST.MODERATION.MANAGE", "INTEREST.AUDIT.VIEW", "INTEREST.CONFIG.VIEW", "VERIFICATION.AUDIT.VIEW"
    ];

    private static readonly string[] VerificationReview = ["VERIFICATION.REVIEW.QUEUE", "VERIFICATION.REVIEW.ASSIGN", "VERIFICATION.EVIDENCE.VIEW", "VERIFICATION.DECISION.MAKE"];

    private static readonly string[] VerificationSelf = ["VERIFICATION.TYPE.VIEW", "VERIFICATION.CASE.CREATE", "VERIFICATION.CASE.VIEW.OWN", "VERIFICATION.EVIDENCE.UPLOAD", "VERIFICATION.CASE.WITHDRAW", "VERIFICATION.APPEAL.CREATE"];

    private static readonly string[] Matchmaking = ["PROFILE.REVIEW.APPROVE", "PROFILE.PUBLISH", "PROFILE.UNPUBLISH", "PROFILE.MEDIA.MODERATE", "PROFILE.DOCUMENT.MODERATE", "MATCHING.RECOMMENDATION.VIEW", "MATCHING.OVERRIDE.MANAGE", "INTEREST.ONBEHALF.SEND", "CRM.FOLLOWUP.CREATE", "CRM.NOTE.CREATE", .. VerificationReview, .. InterestAssistance];

    private static readonly string[] ChatSelf = ["CHAT.CONVERSATION.VIEW", "CHAT.CONVERSATION.CREATE", "CHAT.MESSAGE.SEND", "CHAT.MESSAGE.EDIT", "CHAT.MESSAGE.DELETE", "CHAT.MESSAGE.READ", "CHAT.ATTACHMENT.UPLOAD", "CHAT.ATTACHMENT.DOWNLOAD", "CHAT.CONVERSATION.MUTE", "CHAT.CONVERSATION.ARCHIVE", "CHAT.REPORT.CREATE"];

    private static readonly string[] CommerceSelf = ["SUBSCRIPTION.CATALOG.VIEW", "SUBSCRIPTION.CREATE", "SUBSCRIPTION.VIEW.OWN", "SUBSCRIPTION.CANCEL", "SUBSCRIPTION.USAGE.VIEW", "PAYMENT.ORDER.CREATE", "PAYMENT.ORDER.VIEW.OWN", "PAYMENT.INVOICE.VIEW.OWN", "PAYMENT.REFUND.REQUEST"];

    private static readonly string[] PaymentDesk = ["PAYMENT.TRANSACTION.VIEW", "PAYMENT.OFFLINE.RECORD", "PAYMENT.REFUND.REQUEST"];

    private static readonly string[] PaymentSupervision = ["PAYMENT.OFFLINE.CONFIRM", "PAYMENT.REFUND.APPROVE", "PAYMENT.REFUND.REJECT"];

    private static readonly string[] PrivacySelf = ["PRIVACY.BLOCK.CREATE", "PRIVACY.BLOCK.VIEW.OWN", "SAFETY.REPORT.CREATE", "SAFETY.REPORT.VIEW.OWN", "PRIVACY.DATA_REQUEST.CREATE", "PRIVACY.DATA_REQUEST.VIEW.OWN"];

    private static readonly string[] SafetyModeration = ["SAFETY.MODERATION.VIEW", "SAFETY.MODERATION.ASSIGN", "SAFETY.MODERATION.ACTION"];

    private static readonly string[] TenantSelfService = ["TENANT.VIEW.OWN", "TENANT.USER.VIEW", "TENANT.USER.INVITE", "TENANT.USER.MANAGE", "TENANT.BRANDING.MANAGE", "TENANT.CONFIG.VIEW", "TENANT.AUDIT.VIEW"];

    private static readonly string[] UserAdministration = [UserView, UserCreate, UserUpdate, UserUnlock, RoleView, RoleAssign, PermissionView, SessionViewAny];

    public static readonly IReadOnlyList<RoleDefinition> All =
    [
        new(PlatformSuperAdmin, "Platform super admin", "Full control of the platform.", RoleScope.Platform, PermissionCatalogue.All.Select(permission => permission.Code).ToList()),
        new(PlatformSupport, "Platform support", "Helps members with sign-in and account problems.", RoleScope.Platform, [.. Self, UserView, UserUnlock, SessionViewAny, SessionRevokeAny, PermissionView, "MEMBER.PROFILE.VIEW", "MEMBER.VIEW", "MEMBER.HISTORY.VIEW", "MEMBER.USER.VIEW", "MEMBER.TENANT.VIEW", "MEMBER.CONSENT.VIEW", "PROFILE.VIEW", "PROFILE.PREVIEW", "PROFILE.HISTORY.VIEW", "PROFILE.CONFIG.VIEW", "ONBOARDING.CASE.VIEW", "PREFERENCE.VIEW", "PREFERENCE.CONFIG.VIEW", "SEARCH.CONFIG.VIEW", "INTEREST.CONFIG.VIEW", "INTEREST.MODERATION.VIEW", "TENANT.VIEW.PLATFORM", "TENANT.AUDIT.VIEW", "PRIVACY.CONSENT.VIEW", "SAFETY.MODERATION.VIEW", "SUBSCRIPTION.ADMIN.VIEW", "SUBSCRIPTION.AUDIT.VIEW", "PAYMENT.TRANSACTION.VIEW"]),
        new(TenantAdmin, "Tenant administrator", "Runs a bureau and its branches.", RoleScope.Tenant, [.. Self, .. UserAdministration, .. MemberWork, .. Matchmaking, .. PaymentDesk, .. PaymentSupervision, UserSuspend, UserReactivate, SessionRevokeAny, TenantAccessManage, "MEMBER.HISTORY.REVERT", "ADMIN.BACKOFFICE.DECIDE", "TENANT.CONFIGURATION.UPDATE", "PROFILE.CONFIG.VIEW", "PROFILE.CONFIG.MANAGE", "PREFERENCE.CONFIG.VIEW", "PREFERENCE.CONFIG.MANAGE", "PREFERENCE.CONFIG.PUBLISH", "PREFERENCE.TEMPLATE.MANAGE", "SEARCH.CONFIG.MANAGE", "SEARCH.CONFIG.PUBLISH", "INTEREST.CONFIG.MANAGE", "INTEREST.CONFIG.PUBLISH", .. MemberSupervision, "MEMBER.TENANT.TRANSFER", "MEMBER.SOURCE.MANAGE", .. TenantSelfService, .. SafetyModeration, "SAFETY.MODERATION.APPEAL.REVIEW", "PRIVACY.CONSENT.WITHDRAW", "PRIVACY.BLOCK.REVOKE", "PRIVACY.DATA_REQUEST.PROCESS", "PRIVACY.AUDIT.VIEW"]),
        new(BranchAdmin, "Branch administrator", "Runs a branch and its staff.", RoleScope.Branch, [.. Self, .. UserAdministration, .. MemberWork, .. Matchmaking, .. PaymentDesk, .. PaymentSupervision, .. MemberSupervision, "MEMBER.HISTORY.REVERT", "TENANT.VIEW.OWN", .. SafetyModeration]),
        new(Matchmaker, "Matchmaker", "Works with assisted members of a branch.", RoleScope.Branch, [.. Self, .. MemberWork, .. Matchmaking, .. PaymentDesk]),
        new(BranchStaff, "Branch staff", "Enters member data at a branch.", RoleScope.Branch, [.. Self, .. MemberWork, .. PaymentDesk]),
        new(Member, "Member", "A person looking for a life partner.", RoleScope.User, [.. Self, .. InterestSelf, .. PrivacySelf, .. CommerceSelf, .. ChatSelf, .. VerificationSelf]),
    ];
}
