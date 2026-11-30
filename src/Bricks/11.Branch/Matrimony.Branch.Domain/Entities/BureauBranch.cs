using Matrimony.Branch.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Entities;

public sealed class BureauBranch : AuditableEntity, ITenantScoped
{
    private BureauBranch()
    {
    }

    public Guid TenantId { get; private set; }

    public BureauBranchStatus Status { get; private set; }

    public static BureauBranch Create() => new()
    {
        Status = BureauBranchStatus.Pending
    };

    public void Activate() => Status = BureauBranchStatus.Active;

    public void Archive() => Status = BureauBranchStatus.Archived;
}
