using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestAudit : AuditableEntity
{
    private InterestAudit()
    {
    }

    public Guid? InterestRequestId { get; private set; }

    public Guid? ConnectionId { get; private set; }

    public Guid? PolicyId { get; private set; }

    public Guid ActorUserId { get; private set; }

    public Guid? ActorMemberUserId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public string? Reason { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public string? CorrelationId { get; private set; }

    public string? Metadata { get; private set; }

    public static InterestAudit Write(InterestAuditEntry entry, InterestChange change) =>
        new()
        {
            InterestRequestId = entry.InterestRequestId,
            ConnectionId = entry.ConnectionId,
            PolicyId = entry.PolicyId,
            ActorUserId = change.Actor?.UserId ?? Guid.Empty,
            ActorMemberUserId = change.Actor?.MemberUserId,
            Action = entry.Action,
            Reason = entry.Reason ?? change.Reason,
            OccurredOn = change.Now,
            CorrelationId = change.CorrelationId,
            Metadata = entry.Metadata,
        };
}
