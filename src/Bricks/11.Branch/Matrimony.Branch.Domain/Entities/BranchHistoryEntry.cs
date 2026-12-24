using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Entities;

public sealed class BranchHistoryEntry : AuditableEntity
{
    private BranchHistoryEntry()
    {
    }

    public Guid BranchId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public string? Reason { get; private set; }

    public Guid? ActorUserId { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public static BranchHistoryEntry Record(Guid branchId, string action, BranchChange change) => new()
    {
        BranchId = branchId,
        Action = action,
        Reason = change.Reason,
        ActorUserId = change.ActorUserId,
        OccurredOn = change.Now
    };
}
