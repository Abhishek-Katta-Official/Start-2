using Matrimony.Identity.Domain.Enums;

namespace Matrimony.Identity.Domain.Catalogue;

public static class LegacyRoleMapping
{
    private static readonly (string Code, UserRole Role)[] Ranking =
    [
        (RoleCatalogue.PlatformSuperAdmin, UserRole.PlatformAdmin),
        (RoleCatalogue.TenantAdmin, UserRole.BranchAdmin),
        (RoleCatalogue.BranchAdmin, UserRole.BranchAdmin),
        (RoleCatalogue.Matchmaker, UserRole.Matchmaker),
        (RoleCatalogue.BranchStaff, UserRole.Matchmaker),
        (RoleCatalogue.PlatformSupport, UserRole.Matchmaker),
    ];

    public static UserRole ResolvePrimaryRole(IEnumerable<string> roleCodes)
    {
        var codes = roleCodes.ToHashSet();
        return Ranking.Where(entry => codes.Contains(entry.Code)).Select(entry => entry.Role).DefaultIfEmpty(UserRole.Member).First();
    }

    public static string ToRoleCode(UserRole role) => role switch
    {
        UserRole.PlatformAdmin => RoleCatalogue.PlatformSuperAdmin,
        UserRole.BranchAdmin => RoleCatalogue.BranchAdmin,
        UserRole.Matchmaker => RoleCatalogue.Matchmaker,
        _ => RoleCatalogue.Member
    };
}
