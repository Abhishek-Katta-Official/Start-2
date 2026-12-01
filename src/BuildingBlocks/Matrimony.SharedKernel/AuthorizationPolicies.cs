namespace Matrimony.SharedKernel;

public static class AuthorizationPolicies
{
    public const string SignedIn = "SignedIn";

    public const string Staff = "Staff";

    public const string PlatformAdmin = "PlatformAdmin";

    public const string Supervisor = "Supervisor";

    public const string PermissionPrefix = "permission:";

    public static string Permission(string permissionCode) => PermissionPrefix + permissionCode;
}
