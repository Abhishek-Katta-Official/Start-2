using static Matrimony.Identity.Domain.Catalogue.PermissionCodes;

namespace Matrimony.Identity.Domain.Catalogue;

public static class PermissionCatalogue
{
    public static readonly IReadOnlyList<PermissionDefinition> All =
    [
        new(UserView, "View users", "See user accounts, contacts and status."),
        new(UserCreate, "Create users", "Create or invite user accounts."),
        new(UserUpdate, "Update users", "Change permitted user account fields."),
        new(UserSuspend, "Suspend users", "Suspend an account so it can't sign in.", true),
        new(UserReactivate, "Reactivate users", "Reactivate a suspended or deactivated account.", true),
        new(UserUnlock, "Unlock users", "Unlock an account locked after failed sign-ins."),
        new(UserDeactivate, "Deactivate users", "Deactivate an account.", true),
        new(RoleView, "View roles", "See roles and their permissions."),
        new(RoleCreate, "Create roles", "Create custom roles.", true),
        new(RoleUpdate, "Update roles", "Rename roles and change their permissions.", true),
        new(RoleAssign, "Assign roles", "Assign and revoke roles for users.", true),
        new(PermissionView, "View permissions", "See the permission catalogue and effective permissions."),
        new(PermissionAssign, "Override permissions", "Grant or deny a single permission to a user.", true),
        new(SessionViewSelf, "View own sessions", "See your signed-in devices."),
        new(SessionRevokeSelf, "Revoke own sessions", "Sign out your own devices."),
        new(SessionViewAny, "View any session", "See any user's signed-in devices."),
        new(SessionRevokeAny, "Revoke any session", "Sign out any user's devices.", true),
        new(TenantAccessManage, "Manage tenant access", "Grant and revoke bureau and branch access.", true),
        new("MEMBER.PROFILE.VIEW", "View member records", "Open member records in the Data Entry Portal."),
        new("MEMBER.PROFILE.UPDATE", "Update member records", "Change any section of a member record."),
        new("MEMBER.RECORD.REGISTER", "Register walk-in members", "Register clients at the branch."),
        new("MEMBER.HISTORY.REVERT", "Revert member changes", "Revert a recorded change to a member record.", true),
        new("PROFILE.REVIEW.APPROVE", "Review profiles", "Approve or reject submitted profiles."),
        new("MATCHING.RECOMMENDATION.VIEW", "View recommendations", "See match recommendations for members."),
        new("MATCHING.OVERRIDE.MANAGE", "Curate matches", "Add or remove recommended candidates."),
        new("INTEREST.ONBEHALF.SEND", "Act on interests for a member", "Send and answer interests for assisted members."),
        new("CRM.FOLLOWUP.CREATE", "Create follow-ups", "Plan calls and family meetings."),
        new("CRM.NOTE.CREATE", "Write notes", "Add notes to a member's timeline."),
        new("ADMIN.CONFIGURATION.MANAGE", "Manage configuration", "Change portal UI, preferences and settings.", true),
        new("ADMIN.BACKOFFICE.DECIDE", "Decide back-office cases", "Approve, reject and flag back-office cases.", true),
        new("PAYMENT.REFUND.APPROVE", "Approve refunds", "Approve refund requests.", true),
        new("TENANT.CONFIGURATION.UPDATE", "Configure tenants", "Change bureau and branch configuration.", true),
    ];
}
