using Matrimony.Branch.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Entities;

public sealed class BureauBranch : AuditableEntity, ITenantScoped
{
    private BureauBranch()
    {
    }

    public Guid TenantId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public BureauBranchStatus Status { get; private set; }

    public bool IsActive => Status == BureauBranchStatus.Active;

    public static BureauBranch OpenDefault(Guid tenantId, string name, string city) => new()
    {
        TenantId = tenantId,
        Name = name.Trim(),
        City = city.Trim(),
        Status = BureauBranchStatus.Active
    };

    public void Activate() => Status = BureauBranchStatus.Active;

    public void Archive() => Status = BureauBranchStatus.Archived;
}
