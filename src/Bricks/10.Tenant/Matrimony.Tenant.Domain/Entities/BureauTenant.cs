using Matrimony.Tenant.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Tenant.Domain.Entities;

public sealed class BureauTenant : Entity
{
    private BureauTenant()
    {
    }

    public BureauTenantStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static BureauTenant Create() => new()
    {
        Status = BureauTenantStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = BureauTenantStatus.Active;

    public void Archive() => Status = BureauTenantStatus.Archived;
}
