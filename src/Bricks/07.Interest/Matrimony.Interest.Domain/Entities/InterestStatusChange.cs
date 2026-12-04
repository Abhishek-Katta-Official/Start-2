using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestStatusChange : AuditableEntity
{
    public const int ReasonMaxLength = 500;

    private InterestStatusChange()
    {
    }

    public Guid InterestRequestId { get; private set; }

    public InterestRequestStatus? PreviousStatus { get; private set; }

    public InterestRequestStatus NewStatus { get; private set; }

    public Guid? ChangedByUserId { get; private set; }

    public Guid? ChangedForUserId { get; private set; }

    public InterestSource? Source { get; private set; }

    public string? Reason { get; private set; }

    public DateTimeOffset ChangedOn { get; private set; }

    public string? CorrelationId { get; private set; }

    public static InterestStatusChange Write(Guid interestRequestId, InterestRequestStatus? previous, InterestRequestStatus next, InterestChange change) =>
        new()
        {
            InterestRequestId = interestRequestId,
            PreviousStatus = previous,
            NewStatus = next,
            ChangedByUserId = change.Actor?.UserId,
            ChangedForUserId = change.Actor?.MemberUserId,
            Source = change.Actor?.Source,
            Reason = change.Reason is { Length: > ReasonMaxLength } reason ? reason[..ReasonMaxLength] : change.Reason,
            ChangedOn = change.Now,
            CorrelationId = change.CorrelationId,
        };
}
