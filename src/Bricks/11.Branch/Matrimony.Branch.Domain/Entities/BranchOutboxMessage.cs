using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Entities;

public sealed class BranchOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private BranchOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid TenantId { get; private set; }

    public Guid BranchId { get; private set; }

    public Guid? MemberUserId { get; private set; }

    public Guid? ActorUserId { get; private set; }

    public Guid SubjectId { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static BranchOutboxMessage Create(string eventType, BureauBranch branch, BranchChange change) => new()
    {
        EventType = eventType,
        TenantId = branch.TenantId,
        BranchId = branch.Id,
        ActorUserId = change.ActorUserId,
        SubjectId = branch.Id,
        OccurredOn = change.Now
    };

    public static BranchOutboxMessage Create(string eventType, BranchTransfer transfer, BranchChange change) => new()
    {
        EventType = eventType,
        TenantId = transfer.TenantId,
        BranchId = transfer.ToBranchId,
        MemberUserId = transfer.MemberUserId,
        ActorUserId = change.ActorUserId,
        SubjectId = transfer.Id,
        OccurredOn = change.Now
    };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
