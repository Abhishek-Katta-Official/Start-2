using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Seeds;

public static class MatchmakerStaffSeed
{
    public static object[] Create() =>
    [
        new { Id = SeedIdentifiers.LakshmiMatchmaker, TenantId = SeedIdentifiers.SriLakshmiTenant, BranchId = SeedIdentifiers.HyderabadBranch, UserId = SeedIdentifiers.LakshmiUser, DisplayName = "Lakshmi P.", Languages = "Telugu, Hindi, English", YearsOfExperience = 12, Status = MatchmakerStaffStatus.Active, CapacityLimit = CapacityRules.Default, AssignmentRevision = 0, Revision = 0, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
        new { Id = SeedIdentifiers.KiranMatchmaker, TenantId = SeedIdentifiers.SriLakshmiTenant, BranchId = SeedIdentifiers.KarimnagarBranch, UserId = SeedIdentifiers.KiranUser, DisplayName = "Kiran V.", Languages = "Telugu, English", YearsOfExperience = 7, Status = MatchmakerStaffStatus.Active, CapacityLimit = CapacityRules.Default, AssignmentRevision = 0, Revision = 0, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
        new { Id = SeedIdentifiers.AnithaMatchmaker, TenantId = SeedIdentifiers.SriLakshmiTenant, BranchId = SeedIdentifiers.BengaluruBranch, UserId = SeedIdentifiers.AnithaUser, DisplayName = "Anitha R.", Languages = "Kannada, Telugu, English", YearsOfExperience = 9, Status = MatchmakerStaffStatus.Active, CapacityLimit = CapacityRules.Default, AssignmentRevision = 0, Revision = 0, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false }
    ];
}
