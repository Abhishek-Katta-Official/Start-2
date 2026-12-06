using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Infrastructure.Persistence.Seeds;

public static class BureauTenantSeed
{
    public static object[] Create() =>
    [
        new
        {
            Id = SeedIdentifiers.SriLakshmiTenant,
            Code = "SLMB",
            LegalName = "Sri Lakshmi Marriage Bureau",
            DisplayName = "Sri Lakshmi Marriage Bureau",
            City = "Hyderabad",
            TenantType = TenantType.Bureau,
            Status = BureauTenantStatus.Active,
            CountryCode = "IN",
            DefaultCurrency = "INR",
            DefaultTimeZone = "Asia/Kolkata",
            DefaultCulture = "en-IN",
            ActivatedOn = (DateTimeOffset?)SeedIdentifiers.SeededOn,
            CreatedOn = SeedIdentifiers.SeededOn,
            CreatedBy = "seed",
            IsDeleted = false
        }
    ];
}
