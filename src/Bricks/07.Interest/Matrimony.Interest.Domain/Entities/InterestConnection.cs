using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestConnection : AuditableEntity
{
    private InterestConnection()
    {
    }

    public Guid MemberAUserId { get; private set; }

    public Guid MemberBUserId { get; private set; }

    public InterestConnectionStatus Status { get; private set; }

    public Guid EstablishedByInterestId { get; private set; }

    public DateTimeOffset EstablishedOn { get; private set; }

    public DateTimeOffset? ClosedOn { get; private set; }

    public Guid? ClosedByUserId { get; private set; }

    public string? ClosureReason { get; private set; }

    public Guid? TenantId { get; private set; }

    public bool IsOpen => Status is InterestConnectionStatus.Active or InterestConnectionStatus.Paused;

    public static InterestConnection Establish(InterestRequest establishedBy, DateTimeOffset now)
    {
        var (first, second) = InterestConnectionRules.Order(establishedBy.SenderUserId, establishedBy.ReceiverUserId);
        return new()
        {
            MemberAUserId = first,
            MemberBUserId = second,
            Status = InterestConnectionStatus.Active,
            EstablishedByInterestId = establishedBy.Id,
            EstablishedOn = now,
            TenantId = establishedBy.SenderTenantId,
        };
    }

    public bool Includes(Guid memberUserId) => MemberAUserId == memberUserId || MemberBUserId == memberUserId;

    public Guid OtherMember(Guid memberUserId) => MemberAUserId == memberUserId ? MemberBUserId : MemberAUserId;

    public void Close(InterestChange change)
    {
        if (change.Actor is { IsStaff: false } actor && !Includes(actor.MemberUserId)) throw InterestErrors.NotAuthorized("members");
        if (!IsOpen) throw new BusinessRuleException("interest.connection_closed", "This connection is already closed.");
        (Status, ClosedOn, ClosedByUserId, ClosureReason) = (InterestConnectionStatus.Closed, change.Now, change.Actor?.UserId, change.Reason);
    }

    public bool BlockIfOpen(DateTimeOffset now)
    {
        if (!IsOpen) return false;
        (Status, ClosedOn, ClosureReason) = (InterestConnectionStatus.Blocked, now, "A safety restriction applies to this pair.");
        return true;
    }
}
