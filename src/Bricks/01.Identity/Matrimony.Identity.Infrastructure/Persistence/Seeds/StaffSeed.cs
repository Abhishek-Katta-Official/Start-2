using Matrimony.Identity.Domain.Catalogue;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Infrastructure.Persistence.Seeds;

public static class StaffSeed
{
    public static readonly IReadOnlyList<(Guid UserId, string Phone, string DisplayName, string RoleCode, Guid? BranchId)> Members =
    [
        (SeedIdentifiers.PlatformAdminUser, "+919000000000", "Platform Admin", RoleCatalogue.PlatformSuperAdmin, null),
        (SeedIdentifiers.LakshmiUser, "+919000000001", "Lakshmi P.", RoleCatalogue.Matchmaker, SeedIdentifiers.HyderabadBranch),
        (SeedIdentifiers.KiranUser, "+919000000002", "Kiran V.", RoleCatalogue.Matchmaker, SeedIdentifiers.KarimnagarBranch),
        (SeedIdentifiers.AnithaUser, "+919000000003", "Anitha R.", RoleCatalogue.Matchmaker, SeedIdentifiers.BengaluruBranch),
    ];

    public static object Audit(Guid id) => new { Id = id, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false };
}
