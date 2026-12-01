using Matrimony.Branch.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Infrastructure.Persistence.Seeds;

public static class BureauBranchSeed
{
    public static object[] Create() =>
    [
        new { Id = SeedIdentifiers.HyderabadBranch, TenantId = SeedIdentifiers.SriLakshmiTenant, Name = "Hyderabad - Banjara Hills", City = "Hyderabad", Address = "Road No. 12, Banjara Hills, Hyderabad 500034", PhoneNumber = "+914012345678", Status = BureauBranchStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
        new { Id = SeedIdentifiers.KarimnagarBranch, TenantId = SeedIdentifiers.SriLakshmiTenant, Name = "Karimnagar - Mukarampura", City = "Karimnagar", Address = "Mukarampura Main Road, Karimnagar 505001", PhoneNumber = "+918782234567", Status = BureauBranchStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
        new { Id = SeedIdentifiers.BengaluruBranch, TenantId = SeedIdentifiers.SriLakshmiTenant, Name = "Bengaluru - Jayanagar", City = "Bengaluru", Address = "11th Main, Jayanagar 4th Block, Bengaluru 560011", PhoneNumber = "+918023456789", Status = BureauBranchStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false }
    ];
}
