using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Entities;

public sealed class BranchTransfer : AuditableEntity
{
    private BranchTransfer()
    {
    }

    public Guid TenantId { get; private set; }

    public Guid MemberUserId { get; private set; }

    public Guid FromBranchId { get; private set; }

    public Guid ToBranchId { get; private set; }

    public BranchTransferStatus Status { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public Guid RequestedByUserId { get; private set; }

    public DateTimeOffset RequestedOn { get; private set; }

    public DateTimeOffset ExpiresOn { get; private set; }

    public Guid? DecidedByUserId { get; private set; }

    public DateTimeOffset? DecidedOn { get; private set; }

    public string? DecisionNote { get; private set; }

    public DateTimeOffset? CompletedOn { get; private set; }

    public bool IsOpen => Status == BranchTransferStatus.Requested;

    public static BranchTransfer Request(BureauBranch from, TransferOrder order, BranchChange change) => new()
    {
        TenantId = from.TenantId,
        MemberUserId = order.MemberUserId,
        FromBranchId = from.Id,
        ToBranchId = order.ToBranchId,
        Status = BranchTransferStatus.Requested,
        Reason = order.Reason,
        RequestedByUserId = change.ActorUserId ?? Guid.Empty,
        RequestedOn = change.Now,
        ExpiresOn = change.Now.AddDays(TransferRules.AnswerDays)
    };

    public void Accept(BranchChange change)
    {
        if (change.ActorUserId == RequestedByUserId) throw BranchErrors.SamePerson();
        Answer(BranchTransferStatus.Accepted, change);
    }

    public void Decline(BranchChange change) => Answer(BranchTransferStatus.Declined, change);

    public void Cancel(BranchChange change) => Answer(BranchTransferStatus.Cancelled, change);

    public void RefuseByMember(BranchChange change) => Answer(BranchTransferStatus.RefusedByMember, change);

    public void Expire(DateTimeOffset now)
    {
        if (IsOpen && ExpiresOn <= now) Status = BranchTransferStatus.Expired;
    }

    public bool Withdraw(DateTimeOffset now, string note)
    {
        if (!IsOpen) return false;
        (Status, DecidedOn, DecisionNote) = (BranchTransferStatus.Cancelled, now, note);
        return true;
    }

    public void Forget() => (Reason, DecisionNote) = (string.Empty, null);

    public bool Complete(DateTimeOffset now)
    {
        if (Status != BranchTransferStatus.Accepted) return false;
        (Status, CompletedOn) = (BranchTransferStatus.Completed, now);
        return true;
    }

    public bool Fail(string message)
    {
        if (Status != BranchTransferStatus.Accepted) return false;
        (Status, DecisionNote) = (BranchTransferStatus.Failed, message);
        return true;
    }

    private void Answer(BranchTransferStatus status, BranchChange change)
    {
        if (!IsOpen || ExpiresOn <= change.Now) throw BranchErrors.TransferClosed();
        (Status, DecidedByUserId, DecidedOn, DecisionNote) = (status, change.ActorUserId, change.Now, change.Reason);
    }
}
