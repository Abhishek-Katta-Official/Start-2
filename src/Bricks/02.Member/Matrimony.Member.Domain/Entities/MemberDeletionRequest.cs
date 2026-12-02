using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberDeletionRequest : AuditableEntity
{
    private MemberDeletionRequest()
    {
    }

    public Guid MemberId { get; private set; }

    public Guid RequestedByUserId { get; private set; }

    public DeletionRequestType RequestType { get; private set; }

    public string ReasonCode { get; private set; } = string.Empty;

    public string? Remarks { get; private set; }

    public DeletionRequestStatus Status { get; private set; }

    public DateTimeOffset RequestedOn { get; private set; }

    public DateTimeOffset? ReviewedOn { get; private set; }

    public Guid? ReviewedByUserId { get; private set; }

    public string? ReviewRemarks { get; private set; }

    public DateTimeOffset? CompletedOn { get; private set; }

    public MemberAccountStatus StatusBeforeRequest { get; private set; }

    public bool IsOpen => DeletionRequestRules.IsOpen(Status);

    public static MemberDeletionRequest Open(Guid memberId, DeletionRequestType type, StatusReason reason, MemberAccountStatus statusBeforeRequest, ChangeContext context) => new()
    {
        MemberId = memberId,
        RequestedByUserId = context.ActorUserId ?? Guid.Empty,
        RequestType = type,
        ReasonCode = reason.ReasonCode,
        Remarks = reason.Remarks,
        Status = DeletionRequestStatus.Requested,
        RequestedOn = context.Now,
        StatusBeforeRequest = statusBeforeRequest
    };

    public DeletionRequestStatus Decide(DeletionReviewDecision decision, string? remarks, ChangeContext context)
    {
        Status = DeletionRequestRules.Next(Status, decision);
        (ReviewedOn, ReviewedByUserId, ReviewRemarks) = decision == DeletionReviewDecision.Complete ? (ReviewedOn, ReviewedByUserId, ReviewRemarks) : (context.Now, context.ActorUserId, remarks);
        CompletedOn = Status == DeletionRequestStatus.Completed ? context.Now : CompletedOn;
        return Status;
    }
}
