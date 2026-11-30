using Matrimony.Tenant.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Tenant.Domain.Entities;

public sealed class BureauTenant : AuditableEntity
{
    private BureauTenant()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public BureauTenantStatus Status { get; private set; }

    public bool IsActive => Status == BureauTenantStatus.Active;

    public void Activate() => Status = BureauTenantStatus.Active;

    public void Archive() => Status = BureauTenantStatus.Archived;
}
