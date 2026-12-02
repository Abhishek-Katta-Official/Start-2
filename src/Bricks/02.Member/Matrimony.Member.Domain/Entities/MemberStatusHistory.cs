using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberStatusHistory : AuditableEntity
{
    private MemberStatusHistory()
    {
    }

    public Guid MemberId { get; private set; }

    public MemberAccountStatus? PreviousStatus { get; private set; }

    public MemberAccountStatus NewStatus { get; private set; }

    public string ReasonCode { get; private set; } = string.Empty;

    public string? Remarks { get; private set; }

    public Guid? ChangedByUserId { get; private set; }

    public DateTimeOffset ChangedOn { get; private set; }

    public Guid? CorrelationId { get; private set; }

    public static MemberStatusHistory Record(Guid memberId, MemberAccountStatus? previousStatus, MemberAccountStatus newStatus, StatusReason reason, ChangeContext context) => new()
    {
        MemberId = memberId,
        PreviousStatus = previousStatus,
        NewStatus = newStatus,
        ReasonCode = reason.ReasonCode,
        Remarks = reason.Remarks,
        ChangedByUserId = context.ActorUserId,
        ChangedOn = context.Now,
        CorrelationId = context.CorrelationId
    };
}
