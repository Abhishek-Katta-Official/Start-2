using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Infrastructure.Persistence.Seeds;

public static class BureauBranchSeed
{
    public static object[] Create() =>
    [
        new { Id = SeedIdentifiers.HyderabadBranch, TenantId = SeedIdentifiers.SriLakshmiTenant, Code = "HYD", Name = "Hyderabad - Banjara Hills", Kind = BranchKind.HeadOffice, City = "Hyderabad", Address = "Road No. 12, Banjara Hills, Hyderabad 500034", PhoneNumber = "+914012345678", TimeZoneId = BranchDetailsRules.DefaultTimeZone, Status = BureauBranchStatus.Active, OpenedOn = SeedIdentifiers.SeededOn, Revision = 1, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
        new { Id = SeedIdentifiers.KarimnagarBranch, TenantId = SeedIdentifiers.SriLakshmiTenant, Code = "KNR", Name = "Karimnagar - Mukarampura", Kind = BranchKind.Local, City = "Karimnagar", Address = "Mukarampura Main Road, Karimnagar 505001", PhoneNumber = "+918782234567", TimeZoneId = BranchDetailsRules.DefaultTimeZone, Status = BureauBranchStatus.Active, OpenedOn = SeedIdentifiers.SeededOn, Revision = 1, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
        new { Id = SeedIdentifiers.BengaluruBranch, TenantId = SeedIdentifiers.SriLakshmiTenant, Code = "BLR", Name = "Bengaluru - Jayanagar", Kind = BranchKind.Local, City = "Bengaluru", Address = "11th Main, Jayanagar 4th Block, Bengaluru 560011", PhoneNumber = "+918023456789", TimeZoneId = BranchDetailsRules.DefaultTimeZone, Status = BureauBranchStatus.Active, OpenedOn = SeedIdentifiers.SeededOn, Revision = 1, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false }
    ];
}
