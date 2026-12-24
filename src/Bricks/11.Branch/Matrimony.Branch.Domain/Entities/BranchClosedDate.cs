using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Entities;

public sealed class BranchClosedDate : AuditableEntity
{
    private BranchClosedDate()
    {
    }

    public Guid BranchId { get; private set; }

    public DateOnly Date { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public static BranchClosedDate Create(Guid branchId, ClosedDate closed) => new() { BranchId = branchId, Date = closed.Date, Reason = closed.Reason };

    public ClosedDate ToClosedDate() => new(Date, Reason);
}
