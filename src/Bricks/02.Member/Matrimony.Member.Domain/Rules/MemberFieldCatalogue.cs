using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.Domain.Rules;

public static class MemberFieldCatalogue
{
    public static readonly IReadOnlyList<MemberFieldDefinition> Defaults =
    [
        new("memberType", "Member type", "select", true, true, true, 1, "member-types"),
        new("memberNumber", "Member number", "text", true, false, true, 2, IsProtected: true),
        new("memberStatus", "Member status", "select", true, false, true, 3, PermissionCode: MemberPermissions.Activate, IsProtected: true),
        new("registrationChannel", "Registration channel", "select", true, true, true, 4, "registration-channels"),
        new("memberSourceCode", "Registration source", "select", true, true, true, 5, "member-sources"),
        new("registrationDate", "Registration date", "date", true, false, true, 6, IsProtected: true),
        new("primaryManager", "Primary manager", "user-picker", true, true, true, 7),
        new("tenant", "Bureau", "tenant-picker", true, true, false, 8),
        new("branch", "Branch", "branch-picker", true, true, false, 9),
        new("externalMemberReference", "Bureau reference", "text", true, true, false, 10, HelpText: "The member's ID in the bureau's own records, if any."),
        new("isTestRecord", "Test record", "checkbox", false, true, false, 11, PermissionCode: MemberPermissions.ConfigManage),
    ];

    public static MemberFieldDefinition Require(string propertyName) =>
        Defaults.FirstOrDefault(field => field.PropertyName == propertyName) ?? throw RecordErrors.UnknownField(propertyName);
}
