using Matrimony.SharedKernel.Members;

namespace Matrimony.SharedKernel;

public static class AuthorizationPolicies
{
    public const string SignedIn = "SignedIn";

    public const string Staff = "Staff";

    public const string PlatformAdmin = "PlatformAdmin";

    public const string Supervisor = "Supervisor";

    public const string PermissionPrefix = "permission:";

    public const string MemberAccessPrefix = "member-access:";

    public static string Permission(string permissionCode) => PermissionPrefix + permissionCode;

    public static string PermissionOrMemberAccess(string permissionCode, MemberAccessArea area) => $"{MemberAccessPrefix}{area}:{permissionCode}";
}
