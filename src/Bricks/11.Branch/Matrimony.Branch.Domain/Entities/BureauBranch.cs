using Matrimony.Branch.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Entities;

public sealed class BureauBranch : Entity
{
    private BureauBranch()
    {
    }

    public BureauBranchStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static BureauBranch Create() => new()
    {
        Status = BureauBranchStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = BureauBranchStatus.Active;

    public void Archive() => Status = BureauBranchStatus.Archived;
}
