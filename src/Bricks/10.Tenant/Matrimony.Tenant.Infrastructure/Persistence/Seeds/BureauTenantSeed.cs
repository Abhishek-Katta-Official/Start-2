using Matrimony.Tenant.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Tenant.Infrastructure.Persistence.Seeds;

public static class BureauTenantSeed
{
    public static object[] Create() =>
    [
        new { Id = SeedIdentifiers.SriLakshmiTenant, Name = "Sri Lakshmi Marriage Bureau", Code = "SLMB", City = "Hyderabad", Status = BureauTenantStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false }
    ];
}
